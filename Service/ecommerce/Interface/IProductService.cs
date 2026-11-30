using WepApi.DTOs.ecommerce.Request;
using WepApi.DTOs.ecommerce.Response;
using WepApi.Helpers;

namespace WepApi.Service.ecommerce.Interface;

public interface IProductService
{
    Task<PageResult<ProductResponse>> GetAllAsynce(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<List<ProductResponse>> GetAllAsynce(CancellationToken cancellationToken = default);
    Task<ProductResponse> GetByIdAsynce(int id, CancellationToken cancellationToken = default);
    Task<ProductResponse> CreateAsynce(ProductRequest req, CancellationToken cancellationToken = default);
    Task<ProductResponse> UpdateAsynce(int id, ProductRequest req, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsynce(int id, CancellationToken cancellationToken = default);
}