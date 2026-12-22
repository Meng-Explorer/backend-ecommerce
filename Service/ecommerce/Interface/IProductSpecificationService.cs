using WepApi.DTOs.ecommerce.Request;
using WepApi.DTOs.ecommerce.Response;
using WepApi.Helpers;

namespace WepApi.Service.ecommerce.Interface;

public interface IProductSpecificationService
{
    Task<PageResult<ProductSpecificationsResponse>> GetProductSpecificationsByPageAsync(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<List<ProductSpecificationsResponse>> GetAllProductSpecificationsAsync(CancellationToken cancellationToken = default);
    Task<List<ProductSpecificationsResponse>> GetByProductIdAsync(int productId, CancellationToken cancellationToken = default);
    Task<ProductSpecificationsResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ProductSpecificationsResponse> CreateAsync(ProductSpecificationsReqest req, CancellationToken cancellationToken = default);
    Task<ProductSpecificationsResponse> UpdateAsync(int id, ProductSpecificationsReqest req, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
