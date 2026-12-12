using Barcode.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Barcode.Application;

public interface IAppDbContext
{
    DbSet<Product> Products { get; }
    DbSet<Category> Categories { get; }
    DbSet<Unit> Units { get; }
    DbSet<PrinterProfile> PrinterProfiles { get; }
    DbSet<LabelTemplate> LabelTemplates { get; }
    DbSet<PrintJob> PrintJobs { get; }
    DbSet<PrintJobItem> PrintJobItems { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

public enum AppErrorKind { Validation, NotFound, Conflict }

public sealed class AppException(AppErrorKind kind, string message) : Exception(message)
{
    public AppErrorKind Kind { get; } = kind;
}

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IPrintJobService, PrintJobService>();
        return services;
    }
}
