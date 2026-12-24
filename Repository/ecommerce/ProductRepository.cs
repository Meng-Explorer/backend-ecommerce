using Microsoft.EntityFrameworkCore;
using WepApi.Data;
using WepApi.DTOs.ecommerce.Request;
using WepApi.Exceptions;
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
            .Include(p => p.ProductSpecifications)
            .Include(p => p.Category)
            .Include(p => p.ProductColors)
                .ThenInclude(pc => pc.Color)
            .OrderByDescending(c => c.Id)
            .ToPagedListAsync(page, pageSize);
    }

    public async Task<Products> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var data = await _Context.Products
            .Include(p => p.ProductImages)
            .Include(p => p.ProductSpecifications)
            .Include(p => p.Category)
            .Include(p => p.ProductColors)
                .ThenInclude(pc => pc.Color)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        return data!;
    }

    public async Task<List<Products>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _Context.Products
            .AsNoTracking()
            .Include(p => p.ProductImages)
            .Include(p => p.ProductSpecifications)
            .Include(p => p.Category)
            .Include(p => p.ProductColors)
                .ThenInclude(pc => pc.Color)
            .OrderByDescending(c => c.Id)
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

    public async Task<Products> CreateWithSpecificationsAsync(
        Products product,
        List<ProductSpecifications> specifications,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await _Context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            await _Context.Products.AddAsync(product, cancellationToken);
            await _Context.SaveChangesAsync(cancellationToken);

            if (specifications.Count > 0)
            {
                foreach (var spec in specifications)
                {
                    spec.ProductId = product.Id;
                }

                await _Context.ProductSpecifications.AddRangeAsync(specifications, cancellationToken);
                await _Context.SaveChangesAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
            return product;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Products> UpdateWithSpecificationsAsync(
        Products product,
        List<ProductSpecificationItemRequest>? specifications,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await _Context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            if (_Context.Entry(product).State == EntityState.Detached)
            {
                _Context.Products.Attach(product);
                _Context.Entry(product).State = EntityState.Modified;
            }

            if (specifications != null)
            {
                var existingSpecs = await _Context.ProductSpecifications
                    .Where(s => s.ProductId == product.Id)
                    .ToListAsync(cancellationToken);

                var incomingIds = specifications
                    .Where(s => s.Id.HasValue && s.Id.Value > 0)
                    .Select(s => s.Id!.Value)
                    .ToHashSet();

                var specsToDelete = existingSpecs
                    .Where(s => !incomingIds.Contains(s.Id))
                    .ToList();

                if (specsToDelete.Count > 0)
                {
                    _Context.ProductSpecifications.RemoveRange(specsToDelete);
                }

                foreach (var item in specifications)
                {
                    if (item.Id.HasValue && item.Id.Value > 0)
                    {
                        var specToUpdate = existingSpecs.FirstOrDefault(s => s.Id == item.Id.Value);
                        if (specToUpdate == null)
                        {
                            throw new NotFoundException(
                                $"Product specification with ID {item.Id.Value} not found for product ID {product.Id}.");
                        }

                        specToUpdate.SpecName = item.SpecName!.Trim();
                        specToUpdate.SpecValue = item.SpecValue!.Trim();
                    }
                    else
                    {
                        await _Context.ProductSpecifications.AddAsync(new ProductSpecifications
                        {
                            ProductId = product.Id,
                            SpecName = item.SpecName!.Trim(),
                            SpecValue = item.SpecValue!.Trim()
                        }, cancellationToken);
                    }
                }
            }

            await _Context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            await _Context.Entry(product)
                .Collection(p => p.ProductSpecifications)
                .LoadAsync(cancellationToken);

            return product;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<bool> DeleteWithSpecificationsAsync(
        Products product,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await _Context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var specs = await _Context.ProductSpecifications
                .Where(s => s.ProductId == product.Id)
                .ToListAsync(cancellationToken);

            if (specs.Count > 0)
            {
                _Context.ProductSpecifications.RemoveRange(specs);
            }

            _Context.Products.Remove(product);
            

            await _Context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return true;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}