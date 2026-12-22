using Microsoft.EntityFrameworkCore;
using WepApi.Data;
using WepApi.Helpers;
using WepApi.Models;
using WepApi.Repository.ecommerce.Interface;

namespace WepApi.Repository.ecommerce;

public class CartRepository : ICartRepository
{
    private readonly ApplicationDbContext _context;

    public CartRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<PageResult<Carts>> GetByPageCartAsync(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var data = await _context.Carts
            .Include(a => a.User)
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .ToPagedListAsync(page, pageSize);
        return data;
    }

    public async Task<List<Carts>> GetAllCartsAsync(CancellationToken cancellationToken = default)
    {
        var data = await _context.Carts
            .Include(a => a.User)
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .ToListAsync(cancellationToken);
        return data;
    }

    public async Task<Carts?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Carts
            .Include(a => a.User)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<Carts?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        return await _context.Carts
            .Include(a => a.User)
            .FirstOrDefaultAsync(a => a.UserId == userId, cancellationToken);
    }

    public async Task<Carts> CreateCartAsync(Carts cart, CancellationToken cancellationToken = default)
    {
        await _context.Carts.AddAsync(cart, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return cart;
    }

    public async Task<Carts> UpdateCartAsync(Carts cart, CancellationToken cancellationToken = default)
    {
        _context.Carts.Update(cart);
        await _context.SaveChangesAsync(cancellationToken);
        return cart;
    }

    public async Task<bool> DeleteCartAsync(Carts cart, CancellationToken cancellationToken = default)
    {
        _context.Carts.Remove(cart);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
    
}