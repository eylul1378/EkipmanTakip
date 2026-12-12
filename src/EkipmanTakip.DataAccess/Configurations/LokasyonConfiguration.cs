using EkipmanTakip.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EkipmanTakip.DataAccess.Configurations;

public class LokasyonConfiguration : IEntityTypeConfiguration<Lokasyon>
{
    public void Configure(EntityTypeBuilder<Lokasyon> builder)
    {
        builder.ToTable("Lokasyonlar");
    }
}
