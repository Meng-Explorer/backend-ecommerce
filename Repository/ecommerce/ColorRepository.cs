using Microsoft.EntityFrameworkCore;
using WepApi.Data;
using WepApi.Helpers;
using WepApi.Models;
using WepApi.Repository.ecommerce.Interface;

namespace WepApi.Repository.ecommerce;

public class ColorRepository : IColorRepository
{
    private readonly ApplicationDbContext _context;

    public ColorRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PageResult<Colors>> GetColorsByPageAsync(
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        return await _context.Colors
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToPagedListAsync(page, pageSize);
    }

    public async Task<List<Colors>> GetAllColorsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Colors
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Colors?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.Colors
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<Colors> CreateAsync(Colors color, CancellationToken cancellationToken = default)
    {
        await _context.Colors.AddAsync(color, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return color;
    }

    public async Task<Colors> UpdateAsync(Colors color, CancellationToken cancellationToken = default)
    {
        _context.Colors.Update(color);
        await _context.SaveChangesAsync(cancellationToken);
        return color;
    }

    public async Task<bool> DeleteAsync(Colors color, CancellationToken cancellationToken = default)
    {
        _context.Colors.Remove(color);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
