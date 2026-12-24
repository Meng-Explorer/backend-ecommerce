using WepApi.DTOs.ecommerce.Request;
using WepApi.DTOs.ecommerce.Response;
using WepApi.Helpers;

namespace WepApi.Service.ecommerce.Interface;

public interface IProductColorService
{
    Task<PageResult<ProductColorResponse>> GetByPageAsync(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<List<ProductColorResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<List<ProductColorResponse>> GetByProductIdAsync(int productId, CancellationToken cancellationToken = default);
    Task<List<ProductColorResponse>> GetByColorIdAsync(long colorId, CancellationToken cancellationToken = default);
    Task<ProductColorResponse?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<ProductColorResponse> CreateAsync(ProductColorRequest req, CancellationToken cancellationToken = default);
    Task<ProductColorResponse> UpdateAsync(long id, ProductColorRequest req, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(long id, CancellationToken cancellationToken = default);
}
