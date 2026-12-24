using WepApi.Helpers;
using WepApi.Models;

namespace WepApi.Repository.ecommerce.Interface;

public interface IColorRepository
{
    Task<PageResult<Colors>> GetColorsByPageAsync(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<List<Colors>> GetAllColorsAsync(CancellationToken cancellationToken = default);
    Task<Colors?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<Colors> CreateAsync(Colors color, CancellationToken cancellationToken = default);
    Task<Colors> UpdateAsync(Colors color, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Colors color, CancellationToken cancellationToken = default);
}
