using WepApi.DTOs.ecommerce.Request;
using WepApi.DTOs.ecommerce.Response;
using WepApi.Helpers;

namespace WepApi.Service.ecommerce.Interface;

public interface IProductImageService
{
    Task<PageResult<ProductImageResponse>> GetProductImagesByPageAsync(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<List<ProductImageResponse>> GetProductImagesAllAsync(CancellationToken cancellationToken = default);
    Task<ProductImageResponse?> GetProductImageByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ProductImageResponse> CreateProductImageAsync(ProductImageRequest request, CancellationToken cancellationToken = default);
    Task<ProductImageResponse> UpdateProductImageAsync( int id ,ProductImageRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteProductImageAsync(int id, CancellationToken cancellationToken = default);
}