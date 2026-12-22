using WepApi.DTOs.ecommerce.Request;
using WepApi.DTOs.ecommerce.Response;
using WepApi.Helpers;

namespace WepApi.Service.ecommerce.Interface;

public interface ICartService
{
    Task<PageResult<CartResponse>>  GetByPageCartAsync(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<List<CartResponse>> GetAllCartsAsync(CancellationToken cancellationToken = default);
    Task<CartResponse> GetCartByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<CartResponse> GetCartByUserIdAsync(string userId, CancellationToken cancellationToken = default);
    Task<CartResponse> CreateCartAsync(CartRequest req, CancellationToken cancellationToken = default);
    Task<CartResponse> UpdateCartAsync(int id ,CartRequest req, CancellationToken cancellationToken = default);
    Task<bool> DeleteCartByIdAsync(int id, CancellationToken cancellationToken = default);
}