using EkipmanTakip.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EkipmanTakip.DataAccess.Configurations;

public class BakimPlaniConfiguration : IEntityTypeConfiguration<BakimPlani>
{
    public void Configure(EntityTypeBuilder<BakimPlani> builder)
    {
        builder.ToTable("BakimPlanlari");
        builder.HasIndex(b => b.SonrakiBakimTarihi);

        builder.HasOne(b => b.Ekipman)
               .WithMany(e => e.BakimPlanlari)
               .HasForeignKey(b => b.EkipmanId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
