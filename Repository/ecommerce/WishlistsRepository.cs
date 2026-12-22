using Microsoft.EntityFrameworkCore;
using WepApi.Data;
using WepApi.Helpers;
using WepApi.Models;
using WepApi.Repository.ecommerce.Interface;

namespace WepApi.Repository.ecommerce;

public class WishlistsRepository : IWishlistsRepository
{
    private readonly ApplicationDbContext _context;
    public WishlistsRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<PageResult<Wishlists>> GetAllAsynce(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var query = _context.Wishlists
            .AsNoTracking()
            .Include(p => p.Product)
            .Include(p => p.User);
        
        var totalRecords = await query.CountAsync(cancellationToken);
        
        var items = await query
            .OrderBy(w => w.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PageResult<Wishlists>
        {
            PageNumber = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(totalRecords / (decimal)pageSize),
            Data = items
        };

    }

    public async Task<Wishlists?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Wishlists
            .AsNoTracking()
            .Include(p => p.Product)
                .ThenInclude(p => p!.ProductImages)
            .Include(p => p.User)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<List<Wishlists>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Wishlists
            .AsNoTracking()
            .Include(p => p.Product)
                .ThenInclude(p => p!.ProductImages)
            .Include(p => p.User)
            .OrderBy(c => c.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Wishlists>> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        return await _context.Wishlists
            .AsNoTracking()
            .Include(p => p.Product)
                .ThenInclude(p => p!.ProductImages)
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Wishlists?> GetByUserAndProductAsync(string userId, int productId, CancellationToken cancellationToken = default)
    {
        return await _context.Wishlists
            .AsNoTracking()
            .Include(p => p.Product)
                .ThenInclude(p => p!.ProductImages)
            .FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId, cancellationToken);
    }

    public async Task<Wishlists> CreateAsync(Wishlists wishlists, CancellationToken cancellationToken = default)
    {
        await _context.Wishlists.AddAsync(wishlists, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return wishlists;
    }

    public async Task<Wishlists> UpdateAsync(Wishlists wishlists, CancellationToken cancellationToken = default)
    {
        _context.Wishlists.Update(wishlists);
        await _context.SaveChangesAsync(cancellationToken);
        return wishlists;
    }

    public async Task<bool> DeleteAsync(Wishlists wishlists, CancellationToken cancellationToken = default)
    {
        _context.Wishlists.Remove(wishlists);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}