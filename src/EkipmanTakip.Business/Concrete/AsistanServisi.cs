using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.Business.YapayZeka;
using EkipmanTakip.DataAccess.Context;

namespace EkipmanTakip.Business.Concrete;

/// <summary>Asistanın durumu (panelde gösterilir).</summary>
public enum AsistanDurumu { Hazirlaniyor, Hazir, OllamaYok, ModelYok, Hata }

/// <summary>
/// Soru-cevap asistanı. Bilgisayardaki yerel dil modeline (Ollama) uygulamanın kullanım rehberini
/// ve veritabanından o an hesaplanan güncel bilgileri verir; model sadece bu bilgilere dayanarak cevaplar.
/// Böylece sayılar uydurulmaz: "en riskli ekipman" gibi bilgileri program hesaplar, model cümleye döker.
/// </summary>
public class AsistanServisi
{
    public const string VarsayilanModel = "gemma3:4b";
    private const int HatirlananMesajSayisi = 6;
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");
    private static readonly Regex EkipmanKodu = new(@"\b([A-Za-zÇĞİÖŞÜçğıöşü]{3})[- ]?(\d{3})\b");

    private readonly OllamaIstemcisi _ollama = new();
    private readonly Func<EkipmanTakipContext> _contextOlustur;
    private readonly List<SohbetMesaji> _gecmis = new();

    public AsistanServisi(Func<EkipmanTakipContext>? contextOlustur = null, string model = VarsayilanModel)
    {
        _contextOlustur = contextOlustur ?? (() => new EkipmanTakipContext());
        Model = model;
    }

    public string Model { get; }

    public AsistanDurumu Durum { get; private set; } = AsistanDurumu.Hazirlaniyor;

    /// <summary>Ollama'yı (gerekirse) başlatır, modelin yüklü olduğunu kontrol eder ve modeli belleğe alır.</summary>
    public async Task<AsistanDurumu> HazirlaAsync()
    {
        try
        {
            Durum = AsistanDurumu.Hazirlaniyor;
            if (!await _ollama.GerekirseBaslatAsync())
                return Durum = AsistanDurumu.OllamaYok;
            if (!await _ollama.ModelVarMiAsync(Model))
                return Durum = AsistanDurumu.ModelYok;
            await _ollama.IsitAsync(Model);
            return Durum = AsistanDurumu.Hazir;
        }
        catch (Exception)
        {
            return Durum = AsistanDurumu.Hata;
        }
    }

    /// <summary>Konuşmayı unutur (yeni sohbet).</summary>
    public void Temizle() => _gecmis.Clear();

    /// <summary>
    /// Soruyu cevaplar. Cevap parça parça geldikçe <paramref name="parcaGeldi"/> çağrılır.
    /// <paramref name="aktifEkran"/>: kullanıcının o an bulunduğu ekranın adı ("bu ekranda ne yapabilirim?" için).
    /// </summary>
    public async Task<string> SorAsync(string soru, string? aktifEkran, Action<string>? parcaGeldi = null,
                                       CancellationToken iptal = default)
    {
        // Yetkisi olmayan bir konu sorulduysa cevabı model değil program verir (model bilgi uyduramaz).
        if (YetkisizKonuCevabi(soru) is { } yetkiYok)
        {
            parcaGeldi?.Invoke(yetkiYok);
            return yetkiYok;
        }

        if (Durum != AsistanDurumu.Hazir && await HazirlaAsync() != AsistanDurumu.Hazir)
            throw new InvalidOperationException(DurumMesaji(Durum));

        var mesajlar = new List<SohbetMesaji>
        {
            new("system", SistemTalimati()),
            new("system", await BaglamOlusturAsync(soru, aktifEkran)),
        };
        mesajlar.AddRange(_gecmis.TakeLast(HatirlananMesajSayisi));
        mesajlar.Add(new("user", soru));

        var cevap = await _ollama.SohbetAsync(Model, mesajlar, parcaGeldi, iptal);
        _gecmis.Add(new("user", soru));
        _gecmis.Add(new("assistant", cevap));
        return cevap;
    }

    /// <summary>Soru, kullanıcının görme yetkisi olmayan risk/tahmin bilgisini istiyorsa sabit bir cevap döner.</summary>
    public static string? YetkisizKonuCevabi(string soru)
    {
        var s = soru.ToLower(Tr);
        var oturum = Oturum.Ornek;
        bool riskSoruyor = new[] { "risk", "fmea", "tehlikeli" }.Any(s.Contains);
        bool tahminSoruyor = new[] { "tahmin", "yapay zeka", "olasılı" }.Any(s.Contains);
        if ((riskSoruyor && !oturum.YetkiliMi(Yetki.RiskDegerlendirme)) ||
            (tahminSoruyor && !oturum.YetkiliMi(Yetki.YapayZeka)))
            return "Risk değerlendirmesi ve yapay zeka tahminlerini görme yetkiniz yok. " +
                   "Bu bilgiler için yöneticinize veya teknisyene danışabilirsiniz.";
        return null;
    }

    public static string DurumMesaji(AsistanDurumu durum) => durum switch
    {
        AsistanDurumu.Hazir => "Hazır",
        AsistanDurumu.Hazirlaniyor => "Model yükleniyor...",
        AsistanDurumu.OllamaYok => "Ollama bulunamadı veya başlatılamadı. Ollama'nın kurulu olduğundan emin olun.",
        AsistanDurumu.ModelYok => $"'{VarsayilanModel}' modeli yüklü değil. Komut satırında: ollama pull {VarsayilanModel}",
        _ => "Asistana bağlanılamadı.",
    };

    // ---- Modele verilen bilgiler ----

    private static string SistemTalimati() => """
        Sen "Ekipman Arıza Risk Değerlendirme ve Bakım Takip Sistemi" adlı masaüstü uygulamasının asistanısın.
        Fabrikadaki ekipmanların arızalarını, bakımlarını ve arıza risklerini takip eden kullanıcılara yardım edersin.

        Kurallar:
        - Her zaman Türkçe, KISA ve sade cevap ver: en fazla 8 satır. Giriş ve kapanış cümlesi yazma, doğrudan cevaba geç.
        - Kullanıcı birden fazla şey isterse (ör. "en riskli 5 ekipman") istenen sayıda maddeyi her biri ayrı satırda
          "- " ile başlayan bir liste olarak eksiksiz yaz.
        - "En riskli" sorulduğunda hem FMEA risk puanına hem de yapay zekanın 30 günlük arıza tahminine göre cevap verebilirsin;
          hangisini kullandığını belirt.
        - Sayıları ve ekipman bilgilerini SADECE sana verilen "GÜNCEL VERİLER" bölümünden al. Orada olmayan bir bilgiyi uydurma;
          bilmiyorsan "Bu bilgiye erişimim yok" de ve kullanıcıyı ilgili ekrana yönlendir.
        - Ekipmanları kodlarıyla birlikte yaz (ör. PRS-003 - Abkant Pres).
        - Uygulamanın nasıl kullanılacağı sorulursa "UYGULAMA REHBERİ" bölümüne göre cevap ver.
        - Bakım ve arıza konusunda genel tavsiye isteyenlere kısa, pratik öneriler verebilirsin.

        UYGULAMA REHBERİ (sol menüdeki ekranlar):
        - Gösterge: özet kartlar, tesis planı (her altıgen bir ekipman), bugün ilgilenilecek işler ve grafikler.
          Üstte "Arıza bildir", "Bakım takvimi" ve "Rapor al" düğmeleri vardır.
        - Ekipmanlar: ekipman listesi; sağ üstte "Yeni ekipman", listenin üstünde "Düzenle" ve "Sil" düğmeleri;
          kategori, lokasyon ve durum filtreleri. Seçilen ekipmanın ayrıntıları sağda görünür.
        - Kategoriler / Lokasyonlar: ekipman grupları ve bulundukları yerler (sadece yönetici).
        - Arızalar: "Arıza bildir" ile yeni arıza; seçili arıza için "Teknisyen ata", "Parça bekleniyor", "İptal et" ve
          "Çözüldü" düğmeleri. "Pano" görünümünde kartlar sütunlar arasında sürüklenir. "Liste" görünümünde açık
          arızalar vardır; "Kapananları da göster" ile hepsi görünür.
        - Bakım planları: periyodik bakım planları; "Liste" ve "Takvim" görünümü; "Yeni plan" ile plan eklenir; seçili plan
          için "Bakım yapıldı" bakım kaydını açar ve planın sonraki tarihini ileri alır. Arama kutusuna ekipman kodu
          yazılınca takvim o bakımın tarihine gider. Takvimde arızalar değil, planlı bakımlar görünür.
        - Bakım kayıtları: yapılmış bakımların geçmişi; plansız bakım için "Yeni bakım"; tür ve teknisyen filtresi.
        - Risk değerlendirme: her ekipmanın FMEA risk puanı (Olasılık × Şiddet × Tespit, 1-125) ve seviyesi
          (Düşük < 25, Orta 25-59, Yüksek 60-99, Kritik ≥ 100). "Riskleri hesapla" ile yeniden hesaplanır
          (Standart FMEA veya Geçmiş veriye dayalı yöntem). Sağdaki 5×5 matriste bir kutuya tıklamak listeyi süzer.
        - Yapay zeka tahmini: ML.NET modeli her ekipmanın önümüzdeki 30 gün içinde arıza yapma olasılığını tahmin eder;
          sağda modelin başarısı ve en çok dikkate aldığı bilgiler. "Modeli yeniden eğit" güncel kayıtlarla eğitir.
        - Raporlar: hazır raporlar; "PDF'e aktar" ile kaydedilir, "Yazdır" ile yazdırılır.
        - Kullanıcılar: "Yeni kullanıcı", "Şifre sıfırla" ve "Pasifleştir" (sadece yönetici).
        - Her listede arama kutusu ve sağ üstte "Dışa aktar" düğmesi (Excel'e / PDF'e aktar) vardır.
        - Üst çubukta: hızlı arama (Ctrl+K), "Asistan" ve açık / koyu tema düğmeleri. Sol altta kullanıcı adına
          tıklayınca "Şifremi değiştir", "Yazı boyutu" ve "Çıkış yap" açılır.
        - Roller: Yönetici her şeyi yapar; Teknisyen arıza, bakım, risk ve yapay zeka ekranlarını kullanır;
          Operatör ekipmanları görür ve arıza bildirir.
        """;

    /// <summary>
    /// Soruya göre güncel verilerden kısa bir özet hazırlar (sadece kullanıcının yetkili olduğu bilgiler).
    /// Model bu metni "GÜNCEL VERİLER" olarak görür.
    /// </summary>
    public async Task<string> BaglamOlusturAsync(string soru, string? aktifEkran)
    {
        var oturum = Oturum.Ornek;
        var sb = new StringBuilder();
        sb.AppendLine($"GÜNCEL VERİLER ({DateTime.Now.ToString("dd MMMM yyyy dddd, HH:mm", Tr)}):");
        if (oturum.Kullanici is { } kullanici)
            sb.AppendLine($"Kullanıcı: {kullanici.AdSoyad} ({Ad(kullanici.Rol)})");
        if (!string.IsNullOrEmpty(aktifEkran))
            sb.AppendLine($"Kullanıcının şu an açık olan ekranı: {aktifEkran}");

        var ozet = await new GostergePaneliServisi(_contextOlustur).OzetGetirAsync();
        sb.AppendLine($"Toplam ekipman {ozet.ToplamEkipman}, arızalı {ozet.ArizaliEkipman}, açık arıza {ozet.AcikAriza}, " +
                      $"geciken bakım {ozet.GecikenBakim}, bu ay arıza {ozet.BuAyArizaSayisi}, " +
                      $"bu ay maliyet {ozet.BuAyMaliyet.ToString("c0", Tr)}.");

        sb.AppendLine("Açık arızalar:");
        foreach (var a in ozet.AcikArizalar)
            sb.AppendLine($"- {a.Ekipman}: {a.Baslik} (öncelik {Ad(a.Oncelik)}, durum {Ad(a.Durum)}, " +
                          $"bildirim {a.Tarih:dd.MM.yyyy}, teknisyen {a.Teknisyen})");

        // Yetkisi olmayan konular modele açıkça söylenir; yoksa model bilmediği sayıları uydurabilir.
        var yetkisiz = new List<string>();
        if (!oturum.YetkiliMi(Yetki.BakimYonetimi))
            yetkisiz.Add("bakım planları");
        if (!oturum.YetkiliMi(Yetki.RiskDegerlendirme))
            yetkisiz.Add("risk puanları ve en riskli ekipmanlar");
        if (!oturum.YetkiliMi(Yetki.YapayZeka))
            yetkisiz.Add("yapay zeka arıza tahminleri");
        if (yetkisiz.Count > 0)
            sb.AppendLine($"YETKİ: Bu kullanıcı şunları göremez: {string.Join(", ", yetkisiz)}. Bunlar sorulursa " +
                          "hiçbir sayı veya ekipman adı yazma; sadece \"Bu bilgiyi görme yetkiniz yok, yöneticinize danışın.\" de.");

        if (oturum.YetkiliMi(Yetki.BakimYonetimi))
        {
            sb.AppendLine("Geciken ve yaklaşan bakımlar (en acil 8):");
            foreach (var b in ozet.YaklasanBakimlar.Take(8))
                sb.AppendLine($"- {b.Ekipman}: {b.Plan}, tarih {b.Tarih:dd.MM.yyyy} ({b.Durum})");
        }

        // Her ekipmanın FMEA puanı ve yapay zeka tahmini aynı satırda verilir; model iki listeyi
        // kendisi eşleştirmeye çalışınca karıştırabiliyor.
        bool riskYetkisi = oturum.YetkiliMi(Yetki.RiskDegerlendirme);
        bool yzYetkisi = oturum.YetkiliMi(Yetki.YapayZeka);
        var riskler = riskYetkisi ? await new RiskServisi(_contextOlustur).SonDegerlendirmelerAsync() : new();
        var tahminler = yzYetkisi ? await new ArizaTahminServisi(_contextOlustur).TahminleriGetirAsync(kaydet: false) : new();
        var tahminSozlugu = tahminler.ToDictionary(t => t.Ekipman.Id, t => t.OlasilikYuzde);
        string Tahmin(int ekipmanId) => tahminSozlugu.TryGetValue(ekipmanId, out var y) ? $", yapay zeka 30 gün arıza olasılığı %{y}" : "";

        if (riskYetkisi)
        {
            sb.AppendLine("FMEA risk seviyesi dağılımı: " + string.Join(", ",
                riskler.GroupBy(r => r.RiskSeviyesi).OrderByDescending(g => g.Key).Select(g => $"{Ad(g.Key)} {g.Count()}")));
            sb.AppendLine("FMEA risk puanına göre en riskli 5 ekipman:");
            foreach (var r in riskler.Take(5))
                sb.AppendLine($"- {r.Ekipman.Kod} - {r.Ekipman.Ad}: risk puanı {r.RiskPuani} ({Ad(r.RiskSeviyesi)}){Tahmin(r.EkipmanId)}");
        }

        if (yzYetkisi)
        {
            var seviyeler = riskler.ToDictionary(r => r.EkipmanId, r => $", FMEA risk puanı {r.RiskPuani} ({Ad(r.RiskSeviyesi)})");
            sb.AppendLine("Yapay zekaya göre 30 gün içinde arıza olasılığı en yüksek 5 ekipman:");
            foreach (var t in tahminler.Take(5))
                sb.AppendLine($"- {t.Ekipman.Kod} - {t.Ekipman.Ad}: arıza olasılığı %{t.OlasilikYuzde}" +
                              (seviyeler.TryGetValue(t.Ekipman.Id, out var f) ? f : ""));
        }

        await EkipmanAyrintisiEkleAsync(sb, soru);
        return sb.ToString();
    }

    /// <summary>Soruda ekipman kodu geçiyorsa (ör. "PRS-003") o ekipmanın ayrıntıları eklenir.</summary>
    private async Task EkipmanAyrintisiEkleAsync(StringBuilder sb, string soru)
    {
        var kodlar = EkipmanKodu.Matches(soru)
            .Select(m => $"{m.Groups[1].Value.ToUpper(Tr)}-{m.Groups[2].Value}")
            .Distinct().Take(3);
        var ekipmanServisi = new EkipmanServisi(_contextOlustur);
        foreach (var kod in kodlar)
        {
            var e = await ekipmanServisi.KodIleGetirAsync(kod);
            if (e == null)
            {
                sb.AppendLine($"{kod} kodlu bir ekipman kayıtlı değil.");
                continue;
            }
            sb.AppendLine($"{e.Kod} AYRINTILARI: {e.Ad}, kategori {e.Kategori?.Ad}, lokasyon {e.Lokasyon?.Ad}, " +
                          $"durum {Ad(e.Durum)}, kritiklik {Ad(e.Kritiklik)}, marka/model {e.Marka} {e.Model}, " +
                          $"alım {e.AlimTarihi:dd.MM.yyyy} ({e.Yas:0.#} yıl).");

            var arizalar = await new ArizaServisi(_contextOlustur).DetayliListeleAsync(ekipmanId: e.Id);
            sb.AppendLine($"Son 12 ayda {arizalar.Count(a => a.ArizaTarihi > DateTime.Now.AddYears(-1))} arıza. Son arızalar:");
            foreach (var a in arizalar.Take(3))
                sb.AppendLine($"- {a.ArizaTarihi:dd.MM.yyyy}: {a.Baslik} ({Ad(a.Durum)}, duruş {a.DurusSuresiSaat:0.#} saat)");

            if (Oturum.Ornek.YetkiliMi(Yetki.BakimYonetimi))
                foreach (var p in await new BakimPlaniServisi(_contextOlustur).DetayliListeleAsync(e.Id))
                    sb.AppendLine($"- Bakım planı: {p.Ad}, her {p.PeriyotGun} günde, sonraki {p.SonrakiBakimTarihi:dd.MM.yyyy}" +
                                  (p.GeciktiMi ? $" ({p.GecikmeGun} gün gecikmiş)" : ""));

            if (Oturum.Ornek.YetkiliMi(Yetki.RiskDegerlendirme))
            {
                var risk = (await new RiskServisi(_contextOlustur).GecmisAsync(e.Id)).LastOrDefault();
                if (risk != null)
                    sb.AppendLine($"- Risk: puan {risk.RiskPuani} ({Ad(risk.RiskSeviyesi)}), " +
                                  (risk.YapayZekaTahmini is { } yz ? $"yapay zeka 30 gün arıza olasılığı %{yz * 100:0}, " : "") +
                                  $"öneriler: {risk.Oneriler}");
            }
        }
    }

    /// <summary>Enum'un Türkçe adı ([Display(Name = ...)]).</summary>
    private static string Ad(Enum deger)
        => deger.GetType().GetField(deger.ToString())?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? deger.ToString();
}
