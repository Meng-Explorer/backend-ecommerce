using AutoMapper;
using WepApi.DTOs.ecommerce.Request;
using WepApi.DTOs.ecommerce.Response;
using WepApi.Exceptions;
using WepApi.Helpers;
using WepApi.Models;
using WepApi.Repository;
using WepApi.Repository.ecommerce.Interface;
using WepApi.Service.ecommerce.Interface;
using WepApi.Service.Interface;

namespace WepApi.Service.ecommerce;

public class WishlistService : IWishlistService
{
    private readonly IProductRepository _productRepository;
    private readonly IWishlistsRepository _repository;
    private readonly IMapper _mapper;

    public WishlistService( IProductRepository productRepository,
        IWishlistsRepository repository, IMapper mapper)
    {
        _productRepository = productRepository;
        _repository = repository;
        _mapper = mapper;
    }
    public async Task<PageResult<WishlistResponse>> GetAllAsynce(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var wishlist = await _repository.GetAllAsynce(page, pageSize, cancellationToken);
        if (wishlist == null)
        {
            throw new NotFoundException("Product not found");
        }

        return new PageResult<WishlistResponse>
        {
            PageNumber = wishlist.PageNumber,
            PageSize = wishlist.PageSize,
            TotalPages = wishlist.TotalPages,
            TotalRecords = wishlist.TotalRecords,
            Data = _mapper.Map<List<WishlistResponse>>(wishlist.Data)
        };
    }

    public async Task<List<WishlistResponse>> GetAllAsynce(CancellationToken cancellationToken = default)
    {
        var list = await _repository.GetAllAsync(cancellationToken);
        return _mapper.Map<List<WishlistResponse>>(list);
    }

    public async Task<WishlistResponse> GetByIdAsynce(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            throw new ValidationException(new List<string> { "Id must be greater than zero." });
        }

        var entity = await _repository.GetByIdAsync(id, cancellationToken);
        if (entity == null)
        {
            throw new NotFoundException($"Product with ID {id} not found.");
        }

        return _mapper.Map<WishlistResponse>(entity);
    }

    public async Task<WishlistResponse> CreateAsynce(WishlistRequest req, CancellationToken cancellationToken = default)
    {
        if (req == null)
        {
            throw new ArgumentNullException(nameof(req));
        }
        
        if (req.ProductId.HasValue)
        {
            var product = await _productRepository.GetByIdAsync(req.ProductId.Value, cancellationToken);

            if (product == null)
            {
                throw new KeyNotFoundException($"Category with Id '{req.ProductId.Value}' was not found.");
            }
        }
        
        var wishlist = _mapper.Map<Wishlists>(req);
        wishlist.CreatedAt =  DateTime.Now;
        var created = await _repository.CreateAsync(wishlist, cancellationToken);
        return _mapper.Map<WishlistResponse>(created);

    }

    public async Task<WishlistResponse> UpdateAsynce(int id, WishlistRequest req, CancellationToken cancellationToken = default)
    {
        if (req == null)
        {
            throw new ArgumentNullException(nameof(req));
        }
        
        var exist = await _repository.GetByIdAsync(id, cancellationToken);
        if (exist == null)
        {
            throw new KeyNotFoundException($"Product with Id '{id}' was not found.");
        }

        if (req.ProductId.HasValue)
        {
            var category = await _productRepository.GetByIdAsync(req.ProductId.Value, cancellationToken);
            if (category == null)
            {
                throw new KeyNotFoundException($"Category with Id '{req.ProductId.Value}' was not found.");
            }
        }
        
        _mapper.Map(req, exist);

        var updated = await _repository.UpdateAsync(exist, cancellationToken);
        return _mapper.Map<WishlistResponse>(updated);
    }

    public async Task<bool> DeleteAsynce(int id, CancellationToken cancellationToken = default)
    {
        if (id == null)
        {
            throw new ValidationException(new List<string> { "Id must be greater than zero." });
        }

        var existing = await _repository.GetByIdAsync(id, cancellationToken);
        if (existing == null)
        {
            throw new NotFoundException($"Product with ID {id} not found.");
        }
        
        return await _repository.DeleteAsync(existing, cancellationToken);
    }
}