using Barcode.Application;
using Barcode.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Barcode.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<PrinterProfile> PrinterProfiles => Set<PrinterProfile>();
    public DbSet<LabelTemplate> LabelTemplates => Set<LabelTemplate>();
    public DbSet<PrintJob> PrintJobs => Set<PrintJob>();
    public DbSet<PrintJobItem> PrintJobItems => Set<PrintJobItem>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.HasDefaultSchema("bp");

        b.Entity<Category>(e => { e.ToTable("Category"); e.Property(x => x.Name).HasMaxLength(100).IsRequired(); });
        b.Entity<Unit>(e => { e.ToTable("Unit"); e.Property(x => x.Name).HasMaxLength(50).IsRequired(); });

        b.Entity<Product>(e =>
        {
            e.ToTable("Product");
            e.Property(x => x.Code).HasMaxLength(50).IsRequired();
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.Property(x => x.Barcode).HasMaxLength(64);
            e.Property(x => x.SalePrice).HasPrecision(18, 2);
            e.Property(x => x.RowVersion).IsRowVersion();
            e.HasIndex(x => x.Code).IsUnique();
            e.HasIndex(x => x.Barcode).IsUnique().HasFilter("[Barcode] IS NOT NULL");
            e.HasOne(x => x.Category).WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.Unit).WithMany().HasForeignKey(x => x.UnitId).OnDelete(DeleteBehavior.SetNull);
        });

        b.Entity<PrinterProfile>(e =>
        {
            e.ToTable("PrinterProfile");
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.WindowsPrinterName).HasMaxLength(200);
        });

        b.Entity<LabelTemplate>(e =>
        {
            e.ToTable("LabelTemplate");
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.StoreName).HasMaxLength(100);
            e.Property(x => x.CurrencySymbol).HasMaxLength(10).IsRequired();
            foreach (var p in new[] { nameof(LabelTemplate.WidthMm), nameof(LabelTemplate.HeightMm), nameof(LabelTemplate.GapMm),
                nameof(LabelTemplate.A4TopMarginMm), nameof(LabelTemplate.A4LeftMarginMm), nameof(LabelTemplate.A4RowGapMm),
                nameof(LabelTemplate.A4ColGapMm), nameof(LabelTemplate.OffsetXMm), nameof(LabelTemplate.OffsetYMm) })
                e.Property(p).HasPrecision(6, 2);
            e.Property(x => x.ProductNameFontSize).HasPrecision(4, 1);
            e.Property(x => x.PriceFontSize).HasPrecision(4, 1);
        });

        b.Entity<PrintJob>(e =>
        {
            e.ToTable("PrintJob");
            e.Property(x => x.RequestedBy).HasMaxLength(100).IsRequired();
            e.Property(x => x.ErrorMessage).HasMaxLength(1000);
            e.HasIndex(x => new { x.PrinterProfileId, x.Status });
            e.HasOne(x => x.PrinterProfile).WithMany().HasForeignKey(x => x.PrinterProfileId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.LabelTemplate).WithMany().HasForeignKey(x => x.LabelTemplateId).OnDelete(DeleteBehavior.Restrict);
            e.HasMany(x => x.Items).WithOne().HasForeignKey(x => x.PrintJobId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<PrintJobItem>(e =>
        {
            e.ToTable("PrintJobItem");
            e.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}

public static class PersistenceRegistration
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration config)
    {
        var cs = config.GetConnectionString("Default")
            ?? throw new InvalidOperationException("ConnectionStrings:Default is not configured.");
        services.AddDbContext<AppDbContext>(o => o.UseSqlServer(cs));
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());
        return services;
    }
}
