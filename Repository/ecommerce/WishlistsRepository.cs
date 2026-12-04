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
        return await _context.Wishlists
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToPagedListAsync(page, pageSize);
    }

    public async Task<Wishlists> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var data = await _context.Wishlists.FirstOrDefaultAsync(x => x.Id == id , cancellationToken );
        return data!;
    }

    public async Task<List<Wishlists>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Wishlists
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToListAsync(cancellationToken);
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