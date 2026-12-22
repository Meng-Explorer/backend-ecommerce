using AutoMapper;
using WepApi.DTOs.ecommerce.Request;
using WepApi.DTOs.ecommerce.Response;
using WepApi.Exceptions;
using WepApi.Helpers;
using WepApi.Models;
using WepApi.Repository.ecommerce.Interface;
using WepApi.Service.ecommerce.Interface;

namespace WepApi.Service.ecommerce;

public class ProductSpecificationService : IProductSpecificationService
{
    private readonly IProductSpecificationsRepository _repository;
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public ProductSpecificationService(
        IProductSpecificationsRepository repository,
        IProductRepository productRepository,
        IMapper mapper)
    {
        _repository = repository;
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<PageResult<ProductSpecificationsResponse>> GetProductSpecificationsByPageAsync(
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (page <= 0 || pageSize <= 0)
        {
            throw new ValidationException(new List<string> { "Page and PageSize must be greater than zero." });
        }

        var result = await _repository.GetProductSpecificationsByPageAsync(page, pageSize, cancellationToken);
        if (result == null || result.Data == null)
        {
            throw new NotFoundException("No product specifications found.");
        }

        return new PageResult<ProductSpecificationsResponse>
        {
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalRecords = result.TotalRecords,
            TotalPages = result.TotalPages,
            Data = _mapper.Map<List<ProductSpecificationsResponse>>(result.Data)
        };
    }

    public async Task<List<ProductSpecificationsResponse>> GetAllProductSpecificationsAsync(CancellationToken cancellationToken = default)
    {
        var list = await _repository.GetAllProductSpecificationsAsync(cancellationToken);
        return _mapper.Map<List<ProductSpecificationsResponse>>(list);
    }

    public async Task<List<ProductSpecificationsResponse>> GetByProductIdAsync(int productId, CancellationToken cancellationToken = default)
    {
        if (productId <= 0)
        {
            throw new ValidationException(new List<string> { "ProductId must be greater than zero." });
        }

        var list = await _repository.GetByProductIdAsync(productId, cancellationToken);
        return _mapper.Map<List<ProductSpecificationsResponse>>(list);
    }

    public async Task<ProductSpecificationsResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            throw new ValidationException(new List<string> { "Id must be greater than zero." });
        }

        var specification = await _repository.GetByIdAsync(id, cancellationToken);
        if (specification == null)
        {
            throw new NotFoundException($"Product specification with ID {id} not found.");
        }

        return _mapper.Map<ProductSpecificationsResponse>(specification);
    }

    public async Task<ProductSpecificationsResponse> CreateAsync(ProductSpecificationsReqest req, CancellationToken cancellationToken = default)
    {
        await ValidateRequestAsync(req, cancellationToken);

        var specification = _mapper.Map<ProductSpecifications>(req);
        specification.SpecName = req.SpecName!.Trim();
        specification.SpecValue = req.SpecValue!.Trim();

        var created = await _repository.CreateAsync(specification, cancellationToken);
        return _mapper.Map<ProductSpecificationsResponse>(created);
    }

    public async Task<ProductSpecificationsResponse> UpdateAsync(int id, ProductSpecificationsReqest req, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            throw new ValidationException(new List<string> { "Id must be greater than zero." });
        }

        await ValidateRequestAsync(req, cancellationToken);

        var existing = await _repository.GetByIdAsync(id, cancellationToken);
        if (existing == null)
        {
            throw new NotFoundException($"Product specification with ID {id} not found.");
        }

        _mapper.Map(req, existing);
        existing.SpecName = req.SpecName!.Trim();
        existing.SpecValue = req.SpecValue!.Trim();

        var updated = await _repository.UpdateAsync(existing, cancellationToken);
        return _mapper.Map<ProductSpecificationsResponse>(updated);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            throw new ValidationException(new List<string> { "Id must be greater than zero." });
        }

        var existing = await _repository.GetByIdAsync(id, cancellationToken);
        if (existing == null)
        {
            throw new NotFoundException($"Product specification with ID {id} not found.");
        }

        return await _repository.DeleteAsync(existing, cancellationToken);
    }

    private async Task ValidateRequestAsync(ProductSpecificationsReqest? req, CancellationToken cancellationToken)
    {
        if (req == null)
        {
            throw new BadRequestException("Request body is required.");
        }

        var errors = new List<string>();
        if (req.productId <= 0)
        {
            errors.Add("ProductId must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(req.SpecName))
        {
            errors.Add("SpecName is required.");
        }
        else if (req.SpecName.Trim().Length > 150)
        {
            errors.Add("SpecName cannot exceed 150 characters.");
        }

        if (string.IsNullOrWhiteSpace(req.SpecValue))
        {
            errors.Add("SpecValue is required.");
        }
        else if (req.SpecValue.Trim().Length > 150)
        {
            errors.Add("SpecValue cannot exceed 150 characters.");
        }

        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }

        var product = await _productRepository.GetByIdAsync(req.productId, cancellationToken);
        if (product == null)
        {
            throw new NotFoundException($"Product with ID {req.productId} not found.");
        }
    }
}
