using WepApi.Helpers;
using WepApi.Models;

namespace WepApi.Repository.ecommerce.Interface;

public interface IProductSpecificationsRepository
{
    Task<PageResult<ProductSpecifications>> GetProductSpecificationsByPageAsync(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<List<ProductSpecifications>> GetAllProductSpecificationsAsync(CancellationToken cancellationToken = default);
    Task<List<ProductSpecifications>> GetByProductIdAsync(int productId, CancellationToken cancellationToken = default);
    Task<ProductSpecifications?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ProductSpecifications> CreateAsync(ProductSpecifications specification, CancellationToken cancellationToken = default);
    Task<ProductSpecifications> UpdateAsync(ProductSpecifications specification, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(ProductSpecifications specification, CancellationToken cancellationToken = default);
}
