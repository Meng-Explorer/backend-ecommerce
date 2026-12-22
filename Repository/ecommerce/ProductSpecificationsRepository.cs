using Microsoft.EntityFrameworkCore;
using WepApi.Data;
using WepApi.Helpers;
using WepApi.Models;
using WepApi.Repository.ecommerce.Interface;

namespace WepApi.Repository.ecommerce;

public class ProductSpecificationsRepository : IProductSpecificationsRepository
{
    private readonly ApplicationDbContext _context;

    public ProductSpecificationsRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PageResult<ProductSpecifications>> GetProductSpecificationsByPageAsync(
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        return await _context.ProductSpecifications
            .AsNoTracking()
            .OrderBy(s => s.Id)
            .ToPagedListAsync(page, pageSize);
    }

    public async Task<List<ProductSpecifications>> GetAllProductSpecificationsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.ProductSpecifications
            .AsNoTracking()
            .OrderBy(s => s.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<ProductSpecifications>> GetByProductIdAsync(int productId, CancellationToken cancellationToken = default)
    {
        return await _context.ProductSpecifications
            .AsNoTracking()
            .Where(s => s.ProductId == productId)
            .OrderBy(s => s.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<ProductSpecifications?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.ProductSpecifications
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<ProductSpecifications> CreateAsync(ProductSpecifications specification, CancellationToken cancellationToken = default)
    {
        await _context.ProductSpecifications.AddAsync(specification, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return specification;
    }

    public async Task<ProductSpecifications> UpdateAsync(ProductSpecifications specification, CancellationToken cancellationToken = default)
    {
        _context.ProductSpecifications.Update(specification);
        await _context.SaveChangesAsync(cancellationToken);
        return specification;
    }

    public async Task<bool> DeleteAsync(ProductSpecifications specification, CancellationToken cancellationToken = default)
    {
        _context.ProductSpecifications.Remove(specification);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
