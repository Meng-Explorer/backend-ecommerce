using AutoMapper;
using WepApi.DTOs.ecommerce.Request;
using WepApi.DTOs.ecommerce.Response;
using WepApi.Exceptions;
using WepApi.Helpers;
using WepApi.Models;
using WepApi.Repository.ecommerce.Interface;
using WepApi.Service.ecommerce.Interface;

namespace WepApi.Service.ecommerce;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly ICategoryRepository _categoryRepository;
    private IMapper _mapper;

    public ProductService(IProductRepository repository, IMapper mapper, ICategoryRepository categoryRepository)
    {
        _repository = repository;
        _mapper = mapper;
        _categoryRepository = categoryRepository;
    }
    public async Task<PageResult<ProductResponse>> GetAllAsynce(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var product = await _repository.GetAllAsynce(page, pageSize, cancellationToken);
        if (product == null)
        {
            throw new NotFoundException("Product not found");
        }

        return new PageResult<ProductResponse>
        {
            PageNumber = product.PageNumber,
            PageSize = product.PageSize,
            TotalPages = product.TotalPages,
            TotalRecords = product.TotalRecords,
            Data = _mapper.Map<List<ProductResponse>>(product.Data)
        };
    }

    public async Task<List<ProductResponse>> GetAllAsynce(CancellationToken cancellationToken = default)
    {
        var list = await _repository.GetAllAsync(cancellationToken);
        return _mapper.Map<List<ProductResponse>>(list);
    }

    public async Task<ProductResponse> GetByIdAsynce(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            throw new ValidationException(new List<string> { "Id must be greater than zero." });
        }

        var products = await _repository.GetByIdAsync(id, cancellationToken);
        if (products == null)
        {
            throw new NotFoundException($"Product with ID {id} not found.");
        }

        return _mapper.Map<ProductResponse>(products);
    }

    public async Task<ProductResponse> CreateAsynce(ProductRequest req, CancellationToken cancellationToken = default)
    {
        if (req == null)
        {
            throw new BadRequestException("Request body is required.");
        }

        ValidateSpecifications(req.Specifications);

        if (req.CategoryId.HasValue)
        {
            var category = await _categoryRepository.GetByIdAsync(req.CategoryId.Value, cancellationToken);

            if (category == null)
            {
                throw new NotFoundException($"Category with Id '{req.CategoryId.Value}' was not found.");
            }
        }

        var product = _mapper.Map<Products>(req);
        product.CreatedAt = DateTime.UtcNow;

        var specifications = (req.Specifications ?? new List<ProductSpecificationItemRequest>())
            .Select(s => new ProductSpecifications
            {
                SpecName = s.SpecName!.Trim(),
                SpecValue = s.SpecValue!.Trim()
            })
            .ToList();

        var created = await _repository.CreateWithSpecificationsAsync(product, specifications, cancellationToken);
        return _mapper.Map<ProductResponse>(created);
    }

    public async Task<ProductResponse> UpdateAsynce(int id, ProductRequest req, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            throw new ValidationException("id", "Id must be greater than zero.");
        }

        if (req == null)
        {
            throw new BadRequestException("Request body is required.");
        }

        ValidateSpecifications(req.Specifications);

        var existingProduct = await _repository.GetByIdAsync(id, cancellationToken);
        if (existingProduct == null)
        {
            throw new NotFoundException($"Product with Id '{id}' was not found.");
        }

        if (req.CategoryId.HasValue)
        {
            var category = await _categoryRepository.GetByIdAsync(req.CategoryId.Value, cancellationToken);
            if (category == null)
            {
                throw new NotFoundException($"Category with Id '{req.CategoryId.Value}' was not found.");
            }
        }

        _mapper.Map(req, existingProduct);

        var updated = await _repository.UpdateWithSpecificationsAsync(
            existingProduct,
            req.Specifications,
            cancellationToken);
        return _mapper.Map<ProductResponse>(updated);
    }

    public async Task<bool> DeleteAsynce(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            throw new ValidationException("id", "Id must be greater than zero.");
        }

        var existing = await _repository.GetByIdAsync(id, cancellationToken);
        if (existing == null)
        {
            throw new NotFoundException($"Product with ID {id} not found.");
        }

        return await _repository.DeleteWithSpecificationsAsync(existing, cancellationToken);
    }

    private static void ValidateSpecifications(List<ProductSpecificationItemRequest>? specifications)
    {
        if (specifications == null || specifications.Count == 0)
        {
            return;
        }

        var errors = new Dictionary<string, string[]>();
        var seenIds = new HashSet<int>();

        for (var i = 0; i < specifications.Count; i++)
        {
            var spec = specifications[i];
            var itemErrors = new List<string>();

            if (spec == null)
            {
                errors[$"Specifications[{i}]"] = new[] { "Specification item cannot be null." };
                continue;
            }

            if (spec.Id.HasValue && spec.Id.Value > 0 && !seenIds.Add(spec.Id.Value))
            {
                itemErrors.Add($"Duplicate specification Id '{spec.Id.Value}'.");
            }

            if (string.IsNullOrWhiteSpace(spec.SpecName))
            {
                itemErrors.Add("SpecName is required.");
            }
            else if (spec.SpecName.Trim().Length > 150)
            {
                itemErrors.Add("SpecName cannot exceed 150 characters.");
            }

            if (string.IsNullOrWhiteSpace(spec.SpecValue))
            {
                itemErrors.Add("SpecValue is required.");
            }
            else if (spec.SpecValue.Trim().Length > 150)
            {
                itemErrors.Add("SpecValue cannot exceed 150 characters.");
            }

            if (itemErrors.Count > 0)
            {
                errors[$"Specifications[{i}]"] = itemErrors.ToArray();
            }
        }

        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }
    }
}