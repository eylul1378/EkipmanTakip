using EkipmanTakip.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EkipmanTakip.DataAccess.Configurations;

public class BakimKaydiConfiguration : IEntityTypeConfiguration<BakimKaydi>
{
    public void Configure(EntityTypeBuilder<BakimKaydi> builder)
    {
        builder.ToTable("BakimKayitlari");
        builder.HasIndex(b => b.BakimTarihi);

        builder.HasOne(b => b.Ekipman)
               .WithMany(e => e.BakimKayitlari)
               .HasForeignKey(b => b.EkipmanId)
               .OnDelete(DeleteBehavior.Restrict);

        // Plan silinirse geçmiş bakım kaydı korunur, sadece plan bağlantısı boşaltılır.
        builder.HasOne(b => b.BakimPlani)
               .WithMany(p => p.BakimKayitlari)
               .HasForeignKey(b => b.BakimPlaniId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(b => b.Teknisyen)
               .WithMany(k => k.YaptigiBakimlar)
               .HasForeignKey(b => b.TeknisyenId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
