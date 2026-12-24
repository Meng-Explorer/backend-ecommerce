using AutoMapper;
using WepApi.DTOs.ecommerce.Request;
using WepApi.DTOs.ecommerce.Response;
using WepApi.Exceptions;
using WepApi.Helpers;
using WepApi.Models;
using WepApi.Repository.ecommerce.Interface;
using WepApi.Service.ecommerce.Interface;

namespace WepApi.Service.ecommerce;

public class ProductColorService : IProductColorService
{
    private readonly IProductColorRepository _repository;
    private readonly IProductRepository _productRepository;
    private readonly IColorRepository _colorRepository;
    private readonly IMapper _mapper;

    public ProductColorService(
        IProductColorRepository repository,
        IProductRepository productRepository,
        IColorRepository colorRepository,
        IMapper mapper)
    {
        _repository = repository;
        _productRepository = productRepository;
        _colorRepository = colorRepository;
        _mapper = mapper;
    }

    public async Task<PageResult<ProductColorResponse>> GetByPageAsync(
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (page <= 0 || pageSize <= 0)
        {
            throw new ValidationException("page", "Page and PageSize must be greater than zero.");
        }

        var result = await _repository.GetByPageAsync(page, pageSize, cancellationToken);
        if (result == null || result.Data == null)
        {
            throw new NotFoundException("No product colors found.");
        }

        return new PageResult<ProductColorResponse>
        {
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalRecords = result.TotalRecords,
            TotalPages = result.TotalPages,
            Data = _mapper.Map<List<ProductColorResponse>>(result.Data)
        };
    }

    public async Task<List<ProductColorResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var list = await _repository.GetAllAsync(cancellationToken);
        return _mapper.Map<List<ProductColorResponse>>(list);
    }

    public async Task<List<ProductColorResponse>> GetByProductIdAsync(int productId, CancellationToken cancellationToken = default)
    {
        if (productId <= 0)
        {
            throw new ValidationException("productId", "ProductId must be greater than zero.");
        }

        var list = await _repository.GetByProductIdAsync(productId, cancellationToken);
        return _mapper.Map<List<ProductColorResponse>>(list);
    }

    public async Task<List<ProductColorResponse>> GetByColorIdAsync(long colorId, CancellationToken cancellationToken = default)
    {
        if (colorId <= 0)
        {
            throw new ValidationException("colorId", "ColorId must be greater than zero.");
        }

        var list = await _repository.GetByColorIdAsync(colorId, cancellationToken);
        return _mapper.Map<List<ProductColorResponse>>(list);
    }

    public async Task<ProductColorResponse?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            throw new ValidationException("id", "Id must be greater than zero.");
        }

        var entity = await _repository.GetByIdAsync(id, cancellationToken);
        if (entity == null)
        {
            throw new NotFoundException($"ProductColor with ID {id} not found.");
        }

        return _mapper.Map<ProductColorResponse>(entity);
    }

    public async Task<ProductColorResponse> CreateAsync(ProductColorRequest req, CancellationToken cancellationToken = default)
    {
        await ValidateRequestAsync(req, excludeId: null, cancellationToken);

        var now = DateTime.UtcNow;
        var entity = _mapper.Map<ProductColors>(req);
        entity.CreatedAt = now;
        entity.UpdatedAt = now;

        var created = await _repository.CreateAsync(entity, cancellationToken);
        return _mapper.Map<ProductColorResponse>(created);
    }

    public async Task<ProductColorResponse> UpdateAsync(long id, ProductColorRequest req, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            throw new ValidationException("id", "Id must be greater than zero.");
        }

        var existing = await _repository.GetByIdAsync(id, cancellationToken);
        if (existing == null)
        {
            throw new NotFoundException($"ProductColor with ID {id} not found.");
        }

        await ValidateRequestAsync(req, excludeId: id, cancellationToken);

        existing.ProductId = req.ProductId;
        existing.ColorId = req.ColorId;
        existing.Qty = req.Qty;
        existing.UpdatedAt = DateTime.UtcNow;

        var updated = await _repository.UpdateAsync(existing, cancellationToken);
        return _mapper.Map<ProductColorResponse>(updated);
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
            throw new NotFoundException($"ProductColor with ID {id} not found.");
        }

        return await _repository.DeleteAsync(existing, cancellationToken);
    }

    private async Task ValidateRequestAsync(
        ProductColorRequest? req,
        long? excludeId,
        CancellationToken cancellationToken)
    {
        if (req == null)
        {
            throw new BadRequestException("Request body is required.");
        }

        var errors = new Dictionary<string, string[]>();
        if (req.ProductId <= 0)
        {
            errors["ProductId"] = new[] { "ProductId must be greater than zero." };
        }

        if (req.ColorId <= 0)
        {
            errors["ColorId"] = new[] { "ColorId must be greater than zero." };
        }

        if (req.Qty.HasValue && req.Qty.Value < 0)
        {
            errors["Qty"] = new[] { "Qty cannot be negative." };
        }

        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }

        var product = await _productRepository.GetByIdAsync(req.ProductId, cancellationToken);
        if (product == null)
        {
            throw new NotFoundException($"Product with ID {req.ProductId} not found.");
        }

        var color = await _colorRepository.GetByIdAsync(req.ColorId, cancellationToken);
        if (color == null)
        {
            throw new NotFoundException($"Color with ID {req.ColorId} not found.");
        }

        var exists = await _repository.ExistsAsync(req.ProductId, req.ColorId, excludeId, cancellationToken);
        if (exists)
        {
            throw new BadRequestException($"Color ID {req.ColorId} is already assigned to Product ID {req.ProductId}.");
        }
    }
}
