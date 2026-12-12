using EkipmanTakip.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EkipmanTakip.DataAccess.Configurations;

public class EkipmanConfiguration : IEntityTypeConfiguration<Ekipman>
{
    public void Configure(EntityTypeBuilder<Ekipman> builder)
    {
        builder.ToTable("Ekipmanlar");
        builder.HasIndex(e => e.Kod).IsUnique();

        // Kategorisi veya lokasyonu kullanımda olan kayıt silinemez (Restrict).
        builder.HasOne(e => e.Kategori)
               .WithMany(k => k.Ekipmanlar)
               .HasForeignKey(e => e.KategoriId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Lokasyon)
               .WithMany(l => l.Ekipmanlar)
               .HasForeignKey(e => e.LokasyonId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
