# Ekipman Arıza Risk Değerlendirme ve Bakım Takip Sistemi

Nesne Tabanlı Programlama dersi dönem sonu projesi.

Ekipmanların arızalarını kaydeden, periyodik bakımlarını planlayıp takip eden, her ekipman
için FMEA yöntemiyle **arıza riski** hesaplayan ve **yapay zeka** ile yakın dönem arıza
olasılığını tahmin eden bir Windows masaüstü otomasyon sistemidir.

> Proje geliştirme aşamasındadır.

## Teknolojiler

- C# / .NET 10 — Windows Forms
- DevExpress WinForms 26.1 (arayüz)
- PostgreSQL 17 (veritabanı)
- Entity Framework Core (ORM)
- ML.NET (yapay zeka)

## Proje Yapısı

| Proje | Görevi |
|-------|--------|
| `EkipmanTakip.Entities` | Varlık sınıfları ve enum'lar |
| `EkipmanTakip.DataAccess` | Veritabanı erişimi (DbContext, Repository) |
| `EkipmanTakip.Business` | İş kuralları, risk hesaplama, yapay zeka |
| `EkipmanTakip.WinUI` | DevExpress arayüzü |

Ayrıntılı tasarım için: [docs/TASARIM.md](docs/TASARIM.md)

## Kurulum

Kurulum adımları proje ilerledikçe eklenecektir.
