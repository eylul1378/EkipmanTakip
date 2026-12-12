using EkipmanTakip.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EkipmanTakip.DataAccess.Configurations;

public class ArizaKaydiConfiguration : IEntityTypeConfiguration<ArizaKaydi>
{
    public void Configure(EntityTypeBuilder<ArizaKaydi> builder)
    {
        builder.ToTable("ArizaKayitlari");
        builder.HasIndex(a => a.ArizaTarihi);

        builder.HasOne(a => a.Ekipman)
               .WithMany(e => e.ArizaKayitlari)
               .HasForeignKey(a => a.EkipmanId)
               .OnDelete(DeleteBehavior.Restrict);

        // Kullanıcı tablosuyla iki ayrı ilişki olduğu için ikisi de açıkça tanımlanır.
        builder.HasOne(a => a.BildirenKullanici)
               .WithMany(k => k.BildirdigiArizalar)
               .HasForeignKey(a => a.BildirenKullaniciId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.AtananTeknisyen)
               .WithMany(k => k.AtananArizalar)
               .HasForeignKey(a => a.AtananTeknisyenId)
               .OnDelete(DeleteBehavior.SetNull);
    }
}
