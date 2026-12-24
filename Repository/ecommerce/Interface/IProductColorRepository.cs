using WepApi.Helpers;
using WepApi.Models;

namespace WepApi.Repository.ecommerce.Interface;

public interface IProductColorRepository
{
    Task<PageResult<ProductColors>> GetByPageAsync(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<List<ProductColors>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<List<ProductColors>> GetByProductIdAsync(int productId, CancellationToken cancellationToken = default);
    Task<List<ProductColors>> GetByColorIdAsync(long colorId, CancellationToken cancellationToken = default);
    Task<ProductColors?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int productId, long colorId, long? excludeId = null, CancellationToken cancellationToken = default);
    Task<ProductColors> CreateAsync(ProductColors entity, CancellationToken cancellationToken = default);
    Task<ProductColors> UpdateAsync(ProductColors entity, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(ProductColors entity, CancellationToken cancellationToken = default);
}
