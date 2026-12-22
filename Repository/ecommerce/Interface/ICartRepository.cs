using WepApi.Helpers;
using WepApi.Models;

namespace WepApi.Repository.ecommerce.Interface;

public interface ICartRepository
{
    Task<PageResult<Carts>> GetByPageCartAsync(int page = 1, int pageSize = 10, CancellationToken  cancellationToken = default);
    Task<List<Carts>> GetAllCartsAsync(CancellationToken  cancellationToken = default);
    Task<Carts?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Carts?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);
    Task<Carts> CreateCartAsync(Carts cart, CancellationToken cancellationToken = default);
    Task<Carts> UpdateCartAsync(Carts cart, CancellationToken cancellationToken = default);
    Task<bool> DeleteCartAsync(Carts cart, CancellationToken cancellationToken = default);
}