using WepApi.Helpers;
using WepApi.Models;

namespace WepApi.Repository.ecommerce.Interface;

public interface IWishlistsRepository
{
    Task<PageResult<Wishlists>> GetAllAsynce (int page = 1, int pageSize = 10 , CancellationToken cancellationToken = default);
    Task<Wishlists?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<Wishlists>> GetAllAsync (CancellationToken cancellationToken = default);
    Task<List<Wishlists>> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);
    Task<Wishlists?> GetByUserAndProductAsync(string userId, int productId, CancellationToken cancellationToken = default);
    Task<Wishlists> CreateAsync (Wishlists wishlists, CancellationToken cancellationToken = default);
    Task<Wishlists> UpdateAsync (Wishlists wishlists, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Wishlists wishlists, CancellationToken cancellationToken = default);
}