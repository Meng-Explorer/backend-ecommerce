using WepApi.DTOs.ecommerce.Request;
using WepApi.Helpers;
using WepApi.Models;

namespace WepApi.Repository.ecommerce.Interface;

public interface IProductRepository
{
    Task<PageResult<Products>> GetAllAsynce (int page = 1, int pageSize = 10 , CancellationToken cancellationToken = default);
    Task<Products> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<Products>> GetAllAsync (CancellationToken cancellationToken = default);
    Task<Products> CreateAsync (Products products, CancellationToken cancellationToken = default);
    Task<Products> UpdateAsync (Products products, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Products products, CancellationToken cancellationToken = default);
    Task<Products> CreateWithSpecificationsAsync(Products product,List<ProductSpecifications> specifications,CancellationToken cancellationToken = default);
    Task<Products> UpdateWithSpecificationsAsync(Products product,List<ProductSpecificationItemRequest>? specifications, CancellationToken cancellationToken = default);
    Task<bool> DeleteWithSpecificationsAsync(Products product,CancellationToken cancellationToken = default);
}
