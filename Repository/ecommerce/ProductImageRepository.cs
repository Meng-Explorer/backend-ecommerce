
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

        var query = _context.ProductImages
            .AsNoTracking()
            .Include(p => p.Products);
        
        var totalRecords = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(pi => pi.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PageResult<ProductImage>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize),
            Data = items

        };
    }

    public async Task<List<ProductImage>> GetProductImagesAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.ProductImages
            .AsNoTracking()
            .Include(p => p.Products)
            .OrderBy(pi => pi.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<ProductImage?> GetProductImageByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.ProductImages
            .AsNoTracking()
            .Include(p => p.Products)
            .FirstOrDefaultAsync(pi => pi.Id == id, cancellationToken);
    }

    
    public async Task<ProductImage> CreateProductImageAsync(ProductImage productImage, CancellationToken cancellationToken = default)
    {
        productImage.Products = null;
        await _context.ProductImages.AddAsync(productImage, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return productImage;
    }

    
    public async Task<ProductImage> UpdateProductImageAsync(ProductImage productImage, CancellationToken cancellationToken = default)
    {
        var existing = await _context.ProductImages
            .FirstOrDefaultAsync(pi => pi.Id == productImage.Id, cancellationToken);

        if (existing == null)
        {
            throw new KeyNotFoundException($"ProductImage with Id '{productImage.Id}' was not found.");
        }

        existing.ProductId = productImage.ProductId;
        existing.ImageUrl = productImage.ImageUrl;
        existing.IsPrimary = productImage.IsPrimary;

        await _context.SaveChangesAsync(cancellationToken);
        return existing;
    }

    public async Task<bool> DeleteProductImageByIdAsync(ProductImage productImage, CancellationToken cancellationToken = default)
    {
        var existing = await _context.ProductImages
            .FirstOrDefaultAsync(pi => pi.Id == productImage.Id, cancellationToken);

        if (existing == null)
        {
            return false;
        }

        _context.ProductImages.Remove(existing);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}