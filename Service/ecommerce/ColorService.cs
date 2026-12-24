using System.Text.RegularExpressions;
using AutoMapper;
using WepApi.DTOs.ecommerce.Request;
using WepApi.DTOs.ecommerce.Response;
using WepApi.Exceptions;
using WepApi.Helpers;
using WepApi.Models;
using WepApi.Repository.ecommerce.Interface;
using WepApi.Service.ecommerce.Interface;

namespace WepApi.Service.ecommerce;

public class ColorService : IColorService
{
    private static readonly Regex HexColorRegex = new("^#([0-9A-Fa-f]{6}|[0-9A-Fa-f]{3})$", RegexOptions.Compiled);

    private readonly IColorRepository _repository;
    private readonly IMapper _mapper;

    public ColorService(IColorRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PageResult<ColorResponse>> GetColorsByPageAsync(
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (page <= 0 || pageSize <= 0)
        {
            throw new ValidationException("page", "Page and PageSize must be greater than zero.");
        }

        var result = await _repository.GetColorsByPageAsync(page, pageSize, cancellationToken);
        if (result == null || result.Data == null)
        {
            throw new NotFoundException("No colors found.");
        }

        return new PageResult<ColorResponse>
        {
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalRecords = result.TotalRecords,
            TotalPages = result.TotalPages,
            Data = _mapper.Map<List<ColorResponse>>(result.Data)
        };
    }

    public async Task<List<ColorResponse>> GetAllColorsAsync(CancellationToken cancellationToken = default)
    {
        var list = await _repository.GetAllColorsAsync(cancellationToken);
        return _mapper.Map<List<ColorResponse>>(list);
    }

    public async Task<ColorResponse?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            throw new ValidationException("id", "Id must be greater than zero.");
        }

        var color = await _repository.GetByIdAsync(id, cancellationToken);
        if (color == null)
        {
            throw new NotFoundException($"Color with ID {id} not found.");
        }

        return _mapper.Map<ColorResponse>(color);
    }

    public async Task<ColorResponse> CreateAsync(ColorRequest req, CancellationToken cancellationToken = default)
    {
        ValidateRequest(req);

        var now = DateTime.UtcNow;
        var color = _mapper.Map<Colors>(req);
        color.Name = req.Name!.Trim();
        color.HexCode = string.IsNullOrWhiteSpace(req.HexCode)
            ? null
            : req.HexCode.Trim().ToUpperInvariant();
        color.CreatedAt = now;
        color.UpdatedAt = now;

        var created = await _repository.CreateAsync(color, cancellationToken);
        return _mapper.Map<ColorResponse>(created);
    }

    public async Task<ColorResponse> UpdateAsync(long id, ColorRequest req, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            throw new ValidationException("id", "Id must be greater than zero.");
        }

        ValidateRequest(req);

        var existing = await _repository.GetByIdAsync(id, cancellationToken);
        if (existing == null)
        {
            throw new NotFoundException($"Color with ID {id} not found.");
        }

        existing.Name = req.Name!.Trim();
        existing.HexCode = string.IsNullOrWhiteSpace(req.HexCode)
            ? null
            : req.HexCode.Trim().ToUpperInvariant();
        existing.Status = req.Status;
        existing.UpdatedAt = DateTime.UtcNow;

        var updated = await _repository.UpdateAsync(existing, cancellationToken);
        return _mapper.Map<ColorResponse>(updated);
    }

    public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            throw new ValidationException("id", "Id must be greater than zero.");
        }

        var existing = await _repository.GetByIdAsync(id, cancellationToken);
        if (existing == null)
        {
            throw new NotFoundException($"Color with ID {id} not found.");
        }

        return await _repository.DeleteAsync(existing, cancellationToken);
    }

    private static void ValidateRequest(ColorRequest? req)
    {
        if (req == null)
        {
            throw new BadRequestException("Request body is required.");
        }

        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(req.Name))
        {
            errors["Name"] = new[] { "Color name is required." };
        }
        else if (req.Name.Trim().Length > 100)
        {
            errors["Name"] = new[] { "Color name cannot exceed 100 characters." };
        }

        if (!string.IsNullOrWhiteSpace(req.HexCode))
        {
            var trimmedHex = req.HexCode.Trim();
            if (trimmedHex.Length > 7 || !HexColorRegex.IsMatch(trimmedHex))
            {
                errors["HexCode"] = new[] { "HexCode must be a valid hex color code (e.g. #FF5733)." };
            }
        }

        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }
    }
}
