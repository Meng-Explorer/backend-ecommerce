using Microsoft.EntityFrameworkCore;
using WepApi.Data;
using WepApi.Helpers;
using WepApi.Models;
using WepApi.Repository.ecommerce.Interface;

namespace WepApi.Repository.ecommerce;

public class ProductImageRepository : IProductImageRepository
{
    private readonly ApplicationDbContext _context;
    public ProductImageRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<PageResult<ProductImage>> GetProductImagesByPageAsync(int pageNumber = 1 , int pageSize = 10, CancellationToken cancellationToken = default)
    {
        return await _context.ProductImages.AsNoTracking().OrderBy(c => c.Id)
            .ToPagedListAsync(pageNumber, pageSize);
    }

    public async Task<List<ProductImage>> GetProductImagesAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.ProductImages
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<ProductImage> GetProductImageByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var data = await _context.ProductImages.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        return data!;
    }

    public async Task<ProductImage> CreateProductImageAsync(ProductImage productImage, CancellationToken cancellationToken = default)
    {
        await _context.ProductImages.AddAsync(productImage, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return productImage;
    }

    public async Task<ProductImage> UpdateProductImageAsync(ProductImage productImage, CancellationToken cancellationToken = default)
    {
        _context.ProductImages.Update(productImage);
        await _context.SaveChangesAsync(cancellationToken);
        return productImage;
    }

    public async Task<bool> DeleteProductImageByIdAsync(ProductImage productImage, CancellationToken cancellationToken = default)
    {
        _context.ProductImages.Remove(productImage);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}