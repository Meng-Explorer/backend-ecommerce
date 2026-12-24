using WepApi.DTOs.ecommerce.Request;
using WepApi.DTOs.ecommerce.Response;
using WepApi.Helpers;

namespace WepApi.Service.ecommerce.Interface;

public interface IColorService
{
    Task<PageResult<ColorResponse>> GetColorsByPageAsync(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<List<ColorResponse>> GetAllColorsAsync(CancellationToken cancellationToken = default);
    Task<ColorResponse?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<ColorResponse> CreateAsync(ColorRequest req, CancellationToken cancellationToken = default);
    Task<ColorResponse> UpdateAsync(long id, ColorRequest req, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(long id, CancellationToken cancellationToken = default);
}
