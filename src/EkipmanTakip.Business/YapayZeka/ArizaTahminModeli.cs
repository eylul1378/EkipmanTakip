using EkipmanTakip.Business.Risk;
using Microsoft.ML;
using Microsoft.ML.Calibrators;
using Microsoft.ML.Data;
using Microsoft.ML.Trainers.FastTree;

namespace EkipmanTakip.Business.YapayZeka;

/// <summary>
/// ML.NET ile "ekipman önümüzdeki 30 gün içinde arıza yapar mı?" sorusunu öğrenen model.
/// <para>
/// Eğitim verisi geçmişten üretilir: son bir yıl boyunca her iki haftada bir, her ekipmanın o günkü
/// durumu (arıza sayıları, bakım gecikmesi, yaş...) alınır ve sonraki 30 günde arıza yapıp yapmadığı
/// etiket olarak yazılır. Başarı, modelin eğitimde hiç görmediği son aylarla ölçülür.
/// </para>
/// </summary>
public class ArizaTahminModeli
{
    /// <summary>Tahmin ufku: kaç gün içindeki arıza tahmin ediliyor.</summary>
    public const int TahminGunu = 30;

    private const int AnlikGoruntuAraligiGun = 14;
    private const int GecmisGunSayisi = 365;
    private const int TestGunSayisi = 120;

    private readonly MLContext _ml = new(seed: 1);
    private ITransformer? _model;
    private PredictionEngine<ArizaTahminSatiri, ArizaTahminCiktisi>? _tahminMotoru;

    public bool EgitildiMi => _model != null;

    public ModelBasarisi? Basari { get; private set; }

    /// <summary>Geçmiş kayıtlardan eğitim satırlarını üretir (her satır: bir ekipmanın bir tarihteki durumu).</summary>
    public static List<(DateTime Tarih, ArizaTahminSatiri Satir)> EgitimVerisiOlustur(IReadOnlyList<EkipmanVerisi> veriler, DateTime bugun)
    {
        var satirlar = new List<(DateTime, ArizaTahminSatiri)>();
        var sonTarih = bugun.Date.AddDays(-TahminGunu); // etiketi bilinen en son tarih
        for (var tarih = bugun.Date.AddDays(-GecmisGunSayisi); tarih <= sonTarih; tarih = tarih.AddDays(AnlikGoruntuAraligiGun))
        {
            // O tarihte henüz alınmamış ekipmanlar katılmaz.
            var oGunku = veriler.Where(v => v.Ekipman.AlimTarihi <= tarih.AddDays(-30)).ToList();
            var pencereSonu = tarih.AddDays(TahminGunu);
            foreach (var (ekipman, girdi) in RiskGirdisiOlusturucu.Olustur(oGunku, tarih))
            {
                var veri = oGunku.First(v => ReferenceEquals(v.Ekipman, ekipman));
                bool arizaOldu = veri.Arizalar.Any(a => a.Durum != Entities.Enums.ArizaDurumu.Iptal &&
                                                        a.ArizaTarihi > tarih && a.ArizaTarihi <= pencereSonu);
                satirlar.Add((tarih, ArizaTahminSatiri.Olustur(girdi, arizaOldu)));
            }
        }
        return satirlar;
    }

    /// <summary>
    /// Modeli eğitir. Önce son aylar ayrılıp başarı ölçülür, sonra model tüm veriyle yeniden eğitilir.
    /// </summary>
    public ModelBasarisi Egit(IReadOnlyList<EkipmanVerisi> veriler, DateTime bugun)
    {
        var satirlar = EgitimVerisiOlustur(veriler, bugun);
        if (satirlar.Count < 100 || satirlar.All(s => s.Satir.ArizaOldu) || satirlar.All(s => !s.Satir.ArizaOldu))
            throw new InvalidOperationException("Modeli eğitmek için yeterli arıza geçmişi yok.");

        // Zamana göre ayırma: test dönemi eğitimden sonra gelir, etiket pencereleri çakışmaz.
        var testBaslangic = bugun.Date.AddDays(-TestGunSayisi);
        var egitim = satirlar.Where(s => s.Tarih.AddDays(TahminGunu) <= testBaslangic).Select(s => s.Satir).ToList();
        var test = satirlar.Where(s => s.Tarih >= testBaslangic).Select(s => s.Satir).ToList();

        var egitimVerisi = _ml.Data.LoadFromEnumerable(egitim);
        var testVerisi = _ml.Data.LoadFromEnumerable(test);
        var olcumModeli = HattiOlustur().Fit(egitimVerisi);
        var tahminler = olcumModeli.Transform(testVerisi);
        var m = _ml.BinaryClassification.Evaluate(tahminler);

        // En riskli çeyrek: olasılığı en yüksek %25'lik dilimde gerçek arıza oranı.
        var puanlanan = _ml.Data.CreateEnumerable<PuanlananSatir>(tahminler, reuseRowObject: false)
            .OrderByDescending(p => p.Probability).ToList();
        var ceyrek = puanlanan.Take(Math.Max(1, puanlanan.Count / 4)).ToList();

        // Özellik önemi: her özellik tek tek karıştırılır, AUC ne kadar düşerse o kadar önemlidir.
        // Sonuçlar "Features" sütunundaki sırayla gelir; bu sıra özellik listesinin sırasıdır.
        var onemler = _ml.BinaryClassification.PermutationFeatureImportance(
            olcumModeli.LastTransformer, tahminler, permutationCount: 3);
        var ozellikAdlari = ArizaTahminSatiri.Ozellikler.Values.ToList();

        Basari = new ModelBasarisi
        {
            EgitimTarihi = DateTime.Now,
            EgitimSatirSayisi = egitim.Count,
            TestSatirSayisi = test.Count,
            Dogruluk = m.Accuracy,
            Auc = m.AreaUnderRocCurve,
            Kesinlik = m.PositivePrecision,
            Duyarlilik = m.PositiveRecall,
            F1 = m.F1Score,
            GercekArizaOrani = test.Count(s => s.ArizaOldu) / (double)test.Count,
            EnRiskliCeyrekArizaOrani = ceyrek.Count(p => p.Label) / (double)ceyrek.Count,
            OzellikOnemleri = onemler
                .Select((o, i) => new OzellikOnemi
                {
                    Ad = ozellikAdlari[i],
                    Onem = Math.Max(0, -o.AreaUnderRocCurve.Mean),
                })
                .OrderByDescending(o => o.Onem)
                .ToList(),
        };

        // Son model: tüm satırlarla eğitilir (en güncel aylar da öğrenilsin).
        ModeliAyarla(HattiOlustur().Fit(_ml.Data.LoadFromEnumerable(satirlar.Select(s => s.Satir))));
        return Basari;
    }

    /// <summary>Özellikleri birleştirip FastTree (karar ağaçları) sınıflandırıcısına veren işlem hattı.</summary>
    private EstimatorChain<BinaryPredictionTransformer<CalibratedModelParametersBase<FastTreeBinaryModelParameters, PlattCalibrator>>> HattiOlustur()
        => _ml.Transforms.Concatenate("Features", ArizaTahminSatiri.Ozellikler.Keys.ToArray())
            .Append(_ml.BinaryClassification.Trainers.FastTree(
                numberOfLeaves: 8, numberOfTrees: 120, minimumExampleCountPerLeaf: 20, learningRate: 0.08));

    /// <summary>Bir ekipmanın bugünkü durumuna göre 30 gün içinde arıza olasılığı (0-1).</summary>
    public float Tahmin(RiskGirdisi girdi)
    {
        if (_tahminMotoru == null)
            throw new InvalidOperationException("Model henüz eğitilmedi.");
        // Tahmin motoru aynı anda tek iş yapabilir (ör. yapay zeka ekranı ve asistan birlikte sorarsa).
        lock (_tahminMotoru)
            return _tahminMotoru.Predict(ArizaTahminSatiri.Olustur(girdi)).Probability;
    }

    public void Kaydet(string dosya)
    {
        if (_model == null)
            throw new InvalidOperationException("Model henüz eğitilmedi.");
        Directory.CreateDirectory(Path.GetDirectoryName(dosya)!);
        var sema = _ml.Data.LoadFromEnumerable(Array.Empty<ArizaTahminSatiri>()).Schema;
        _ml.Model.Save(_model, sema, dosya);
    }

    public void Yukle(string dosya, ModelBasarisi? basari)
    {
        ModeliAyarla(_ml.Model.Load(dosya, out _));
        Basari = basari;
    }

    private void ModeliAyarla(ITransformer model)
    {
        _model = model;
        _tahminMotoru = _ml.Model.CreatePredictionEngine<ArizaTahminSatiri, ArizaTahminCiktisi>(model);
    }

    /// <summary>Test sonuçlarını okumak için: gerçek etiket ve modelin verdiği olasılık.</summary>
    private sealed class PuanlananSatir
    {
        public bool Label { get; set; }
        public float Probability { get; set; }
    }
}
