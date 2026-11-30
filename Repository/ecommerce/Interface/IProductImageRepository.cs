using WepApi.Helpers;
using WepApi.Models;

namespace WepApi.Repository.ecommerce.Interface;

public interface IProductImageRepository
{
    Task<PageResult<ProductImage>> GetProductImagesByPageAsync(int pageNumber = 1, int pageSize = 10 , CancellationToken  cancellationToken = default);
    Task<List<ProductImage>> GetProductImagesAllAsync(CancellationToken  cancellationToken = default);
    Task<ProductImage> GetProductImageByIdAsync(int id, CancellationToken  cancellationToken = default);
    Task<ProductImage> CreateProductImageAsync(ProductImage productImage, CancellationToken  cancellationToken = default);
    Task<ProductImage> UpdateProductImageAsync(ProductImage productImage, CancellationToken  cancellationToken = default);
    Task<bool> DeleteProductImageByIdAsync(ProductImage productImage, CancellationToken  cancellationToken = default);
}