using Microsoft.EntityFrameworkCore;
using WepApi.Data;
using WepApi.Helpers;
using WepApi.Models;
using WepApi.Repository.ecommerce.Interface;

namespace WepApi.Repository.ecommerce;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext  _Context;
    public ProductRepository(ApplicationDbContext context)
    {
        _Context = context;
    }
    public async Task<PageResult<Products>> GetAllAsynce(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        return await _Context.Products
            .AsNoTracking()
            .Include(p => p.ProductImages)
            .Include(p => p.Category)
            .OrderBy(c => c.Id)
            .ToPagedListAsync(page, pageSize);
    }

    public async Task<Products> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        
        var data = await _Context.Products.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        return data!;
    }

    public async Task<List<Products>> GetAllAsync(CancellationToken cancellationToken = default)
    {

        return await _Context.Products
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Products> CreateAsync(Products products, CancellationToken cancellationToken = default)
    {
        await _Context.Products.AddAsync(products, cancellationToken);
        await _Context.SaveChangesAsync(cancellationToken);
        return products;
    }

    public async Task<Products> UpdateAsync(Products products, CancellationToken cancellationToken = default)
    {
        _Context.Products.Update(products);
        await _Context.SaveChangesAsync(cancellationToken);
        return products;
    }

    public async Task<bool> DeleteAsync(Products products, CancellationToken cancellationToken = default)
    {
        _Context.Products.Remove(products);
        await _Context.SaveChangesAsync(cancellationToken);
        return true;
    }
}