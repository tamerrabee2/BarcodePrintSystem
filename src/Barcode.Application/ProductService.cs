using Barcode.Domain;
using Microsoft.EntityFrameworkCore;

namespace Barcode.Application;

public interface IProductService
{
    Task<PagedResult<ProductDto>> SearchAsync(string? term, int page, int pageSize, CancellationToken ct);
    Task<ProductDto> GetByBarcodeAsync(string barcode, CancellationToken ct);
    Task<ProductDto> CreateAsync(ProductCreateRequest request, CancellationToken ct);
}

public class ProductService(IAppDbContext db) : IProductService
{
    public async Task<PagedResult<ProductDto>> SearchAsync(string? term, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var q = db.Products.AsNoTracking().Where(p => p.IsActive);
        if (!string.IsNullOrWhiteSpace(term))
        {
            var t = term.Trim();
            q = q.Where(p => p.Name.Contains(t) || p.Code.Contains(t) || (p.Barcode != null && p.Barcode.Contains(t)));
        }
        var total = await q.CountAsync(ct);
        var items = await q.OrderBy(p => p.Name).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(p => new ProductDto(p.Id, p.Code, p.Name, p.Barcode,
                p.Category != null ? p.Category.Name : null, p.Unit != null ? p.Unit.Name : null, p.SalePrice, p.IsActive))
            .ToListAsync(ct);
        return new PagedResult<ProductDto>(items, total, page, pageSize);
    }

    public async Task<ProductDto> GetByBarcodeAsync(string barcode, CancellationToken ct)
    {
        var b = (barcode ?? string.Empty).Trim();
        if (b.Length == 0) throw new AppException(AppErrorKind.Validation, "Barcode is required.");
        var dto = await db.Products.AsNoTracking()
            .Where(p => p.IsActive && (p.Barcode == b || p.Code == b))
            .Select(p => new ProductDto(p.Id, p.Code, p.Name, p.Barcode,
                p.Category != null ? p.Category.Name : null, p.Unit != null ? p.Unit.Name : null, p.SalePrice, p.IsActive))
            .FirstOrDefaultAsync(ct);
        return dto ?? throw new AppException(AppErrorKind.NotFound, "Product not found.");
    }

    public async Task<ProductDto> CreateAsync(ProductCreateRequest r, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(r.Code)) throw new AppException(AppErrorKind.Validation, "Code is required.");
        if (string.IsNullOrWhiteSpace(r.Name)) throw new AppException(AppErrorKind.Validation, "Name is required.");
        if (r.SalePrice < 0) throw new AppException(AppErrorKind.Validation, "Price cannot be negative.");

        var code = r.Code.Trim();
        var barcode = string.IsNullOrWhiteSpace(r.Barcode) ? null : r.Barcode.Trim();

        if (await db.Products.AnyAsync(p => p.Code == code, ct))
            throw new AppException(AppErrorKind.Conflict, "Product code already exists.");
        if (barcode != null && await db.Products.AnyAsync(p => p.Barcode == barcode, ct))
            throw new AppException(AppErrorKind.Conflict, "Barcode already exists.");

        var entity = new Product
        {
            Code = code, Name = r.Name.Trim(), Barcode = barcode,
            CategoryId = r.CategoryId, UnitId = r.UnitId, SalePrice = r.SalePrice
        };
        db.Products.Add(entity);
        await db.SaveChangesAsync(ct);
        return await GetByBarcodeAsync(barcode ?? code, ct);
    }
}
