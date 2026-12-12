using EkipmanTakip.Entities.Abstract;
using EkipmanTakip.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace EkipmanTakip.DataAccess.Context;

/// <summary>
/// Uygulamanın veritabanı ile konuştuğu ana sınıf.
/// Her DbSet veritabanındaki bir tabloyu temsil eder.
/// </summary>
public class EkipmanTakipContext : DbContext
{
    public EkipmanTakipContext()
    {
    }

    public EkipmanTakipContext(DbContextOptions<EkipmanTakipContext> options) : base(options)
    {
    }

    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
    public DbSet<Kategori> Kategoriler => Set<Kategori>();
    public DbSet<Lokasyon> Lokasyonlar => Set<Lokasyon>();
    public DbSet<Ekipman> Ekipmanlar => Set<Ekipman>();
    public DbSet<ArizaKaydi> ArizaKayitlari => Set<ArizaKaydi>();
    public DbSet<BakimPlani> BakimPlanlari => Set<BakimPlani>();
    public DbSet<BakimKaydi> BakimKayitlari => Set<BakimKaydi>();
    public DbSet<RiskDegerlendirmesi> RiskDegerlendirmeleri => Set<RiskDegerlendirmesi>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Parametresiz kurucu kullanıldıysa bağlantı bilgisi ayar dosyasından okunur.
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseNpgsql(VeritabaniAyarlari.BaglantiCumlesiniOku());
        }
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // PostgreSQL'de tarihler saat dilimi olmadan saklanır (uygulama yerel saatle çalışır).
        configurationBuilder.Properties<DateTime>().HaveColumnType("timestamp without time zone");
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configurations klasöründeki tüm IEntityTypeConfiguration sınıfları otomatik uygulanır.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(EkipmanTakipContext).Assembly);
    }

    public override int SaveChanges()
    {
        TarihleriGuncelle();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        TarihleriGuncelle();
        return base.SaveChangesAsync(cancellationToken);
    }

    /// <summary>Kaydedilen her varlığın oluşturma / güncelleme tarihini otomatik doldurur.</summary>
    private void TarihleriGuncelle()
    {
        foreach (var kayit in ChangeTracker.Entries<BaseEntity>())
        {
            if (kayit.State == EntityState.Added)
                kayit.Entity.OlusturmaTarihi = DateTime.Now;
            else if (kayit.State == EntityState.Modified)
                kayit.Entity.GuncellemeTarihi = DateTime.Now;
        }
    }
}
