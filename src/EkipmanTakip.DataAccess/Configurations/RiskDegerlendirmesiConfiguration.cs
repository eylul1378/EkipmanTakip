using EkipmanTakip.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EkipmanTakip.DataAccess.Configurations;

public class RiskDegerlendirmesiConfiguration : IEntityTypeConfiguration<RiskDegerlendirmesi>
{
    public void Configure(EntityTypeBuilder<RiskDegerlendirmesi> builder)
    {
        builder.ToTable("RiskDegerlendirmeleri", t =>
        {
            // Veritabanı seviyesinde de 1-5 aralığı korunur.
            t.HasCheckConstraint("CK_Risk_Olasilik", "\"Olasilik\" BETWEEN 1 AND 5");
            t.HasCheckConstraint("CK_Risk_Siddet", "\"Siddet\" BETWEEN 1 AND 5");
            t.HasCheckConstraint("CK_Risk_Tespit", "\"Tespit\" BETWEEN 1 AND 5");
        });
        builder.HasIndex(r => new { r.EkipmanId, r.DegerlendirmeTarihi });

        builder.HasOne(r => r.Ekipman)
               .WithMany(e => e.RiskDegerlendirmeleri)
               .HasForeignKey(r => r.EkipmanId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
