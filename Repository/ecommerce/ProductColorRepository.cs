using Microsoft.EntityFrameworkCore;
using WepApi.Data;
using WepApi.Helpers;
using WepApi.Models;
using WepApi.Repository.ecommerce.Interface;

namespace WepApi.Repository.ecommerce;

public class ProductColorRepository : IProductColorRepository
{
    private readonly ApplicationDbContext _context;

    public ProductColorRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PageResult<ProductColors>> GetByPageAsync(
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        return await _context.ProductColors
            .AsNoTracking()
            .Include(pc => pc.Product)
            .Include(pc => pc.Color)
            .OrderBy(pc => pc.Id)
            .ToPagedListAsync(page, pageSize);
    }

    public async Task<List<ProductColors>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.ProductColors
            .AsNoTracking()
            .Include(pc => pc.Product)
            .Include(pc => pc.Color)
            .OrderBy(pc => pc.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<ProductColors>> GetByProductIdAsync(int productId, CancellationToken cancellationToken = default)
    {
        return await _context.ProductColors
            .AsNoTracking()
            .Include(pc => pc.Product)
            .Include(pc => pc.Color)
            .Where(pc => pc.ProductId == productId)
            .OrderBy(pc => pc.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<ProductColors>> GetByColorIdAsync(long colorId, CancellationToken cancellationToken = default)
    {
        return await _context.ProductColors
            .AsNoTracking()
            .Include(pc => pc.Product)
            .Include(pc => pc.Color)
            .Where(pc => pc.ColorId == colorId)
            .OrderBy(pc => pc.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<ProductColors?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.ProductColors
            .Include(pc => pc.Product)
            .Include(pc => pc.Color)
            .FirstOrDefaultAsync(pc => pc.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsAsync(
        int productId,
        long colorId,
        long? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        return await _context.ProductColors
            .AsNoTracking()
            .AnyAsync(
                pc => pc.ProductId == productId
                      && pc.ColorId == colorId
                      && (!excludeId.HasValue || pc.Id != excludeId.Value),
                cancellationToken);
    }

    public async Task<ProductColors> CreateAsync(ProductColors entity, CancellationToken cancellationToken = default)
    {
        await _context.ProductColors.AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        await _context.Entry(entity).Reference(e => e.Product).LoadAsync(cancellationToken);
        await _context.Entry(entity).Reference(e => e.Color).LoadAsync(cancellationToken);
        return entity;
    }

    public async Task<ProductColors> UpdateAsync(ProductColors entity, CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);

        await _context.Entry(entity).Reference(e => e.Product).LoadAsync(cancellationToken);
        await _context.Entry(entity).Reference(e => e.Color).LoadAsync(cancellationToken);
        return entity;
    }

    public async Task<bool> DeleteAsync(ProductColors entity, CancellationToken cancellationToken = default)
    {
        _context.ProductColors.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
