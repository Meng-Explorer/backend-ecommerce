using WepApi.DTOs.ecommerce.Request;
using WepApi.DTOs.ecommerce.Response;
using WepApi.Helpers;

namespace WepApi.Service.ecommerce.Interface;

public interface IWishlistService
{
    Task<PageResult<WishlistResponse>> GetAllAsynce(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<List<WishlistResponse>> GetAllAsynce(CancellationToken cancellationToken = default);
    Task<List<WishlistResponse>> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);
    Task<WishlistResponse> GetByIdAsynce(int id, CancellationToken cancellationToken = default);
    Task<WishlistResponse> CreateAsynce(WishlistRequest req, CancellationToken cancellationToken = default);
    Task<WishlistResponse> AddToWishlistAsync(string userId, int productId, CancellationToken cancellationToken = default);
    Task<WishlistResponse> UpdateAsynce(int id, WishlistRequest req, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsynce(int id, CancellationToken cancellationToken = default);
    Task<bool> RemoveByUserAndProductAsync(string userId, int productId, CancellationToken cancellationToken = default);
}