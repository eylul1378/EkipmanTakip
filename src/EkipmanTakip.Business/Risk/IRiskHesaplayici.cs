namespace EkipmanTakip.Business.Risk;

/// <summary>
/// Risk hesaplama yöntemlerinin ortak arayüzü (Strategy deseni).
/// Ekran hangi yöntemin seçildiğini bilmeden bu arayüz üzerinden hesaplatır;
/// yeni bir yöntem eklemek için bu arayüzü uygulayan yeni bir sınıf yazmak yeterlidir.
/// </summary>
public interface IRiskHesaplayici
{
    /// <summary>Yöntemin ekranda görünen adı (kayıtlara da bu ad yazılır).</summary>
    string Ad { get; }

    /// <summary>Yöntemin kısa açıklaması.</summary>
    string Aciklama { get; }

    RiskSonucu Hesapla(RiskGirdisi girdi);
}
