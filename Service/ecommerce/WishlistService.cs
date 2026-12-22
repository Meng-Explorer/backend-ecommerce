using System.Collections.Immutable;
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
    private readonly IUserRepository _userRepository;
    private readonly IWishlistsRepository _repository;
    private readonly IMapper _mapper;

    public WishlistService( IProductRepository productRepository,
        IUserRepository userRepository,
        IWishlistsRepository repository, IMapper mapper)
    {
        
        _productRepository = productRepository;
        _userRepository = userRepository;
        _repository = repository;
        _mapper = mapper;
        
    }
    public async Task<PageResult<WishlistResponse>> GetAllAsynce(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var wishlist = await _repository.GetAllAsynce(page, pageSize, cancellationToken);
        if (wishlist == null)
        {
            throw new NotFoundException("Wishlists not found");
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

    public async Task<List<WishlistResponse>> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ValidationException(new List<string> { "UserId is required." });
        }

        var list = await _repository.GetByUserIdAsync(userId, cancellationToken);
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
            throw new NotFoundException($"Wishlist with ID {id} not found.");
        }

        return _mapper.Map<WishlistResponse>(entity);
    }
    
    public async Task<WishlistResponse> CreateAsynce(WishlistRequest req, CancellationToken cancellationToken = default)
    {
        if (req == null)
        {
            throw new BadRequestException("Request body is required.");
        }

        if (string.IsNullOrWhiteSpace(req.UserId) || !req.ProductId.HasValue || req.ProductId.Value <= 0)
        {
            throw new ValidationException(new List<string> { "Valid UserId and ProductId are required." });
        }

        return await AddToWishlistAsync(req.UserId, req.ProductId.Value, cancellationToken);
    }

    public async Task<WishlistResponse> AddToWishlistAsync(string userId, int productId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ValidationException(new List<string> { "UserId is required." });
        }

        if (productId <= 0)
        {
            throw new ValidationException(new List<string> { "ProductId must be greater than zero." });
        }

        var product = await _productRepository.GetByIdAsync(productId, cancellationToken);
        if (product == null)
        {
            throw new NotFoundException($"Product with Id '{productId}' was not found.");
        }

        var user = await _userRepository.GetUserByIdAsync(userId);
        if (user == null)
        {
            throw new NotFoundException($"User with Id '{userId}' was not found.");
        }

        // Prevent duplicate favorite rows for the same user + product
        var existing = await _repository.GetByUserAndProductAsync(userId, productId, cancellationToken);
        if (existing != null)
        {
            return _mapper.Map<WishlistResponse>(existing);
        }

        var wishlist = new Wishlists
        {
            UserId = userId,
            ProductId = productId,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _repository.CreateAsync(wishlist, cancellationToken);
        var fullEntity = await _repository.GetByIdAsync(created.Id, cancellationToken);
        return _mapper.Map<WishlistResponse>(fullEntity ?? created);
    }
    
    public async Task<WishlistResponse> UpdateAsynce(int id, WishlistRequest req, CancellationToken cancellationToken = default)
    {
        if (req == null)
        {
            throw new BadRequestException("Request body is required.");
        }
        
        var exist = await _repository.GetByIdAsync(id, cancellationToken);
        if (exist == null)
        {
            throw new NotFoundException($"Wishlist with Id '{id}' was not found.");
        }
        
        if (req.ProductId.HasValue)
        {
            var product = await _productRepository.GetByIdAsync(req.ProductId.Value, cancellationToken);
            if (product == null)
            {
                throw new NotFoundException($"Product with Id '{req.ProductId.Value}' was not found.");
            }
        }

        if (!string.IsNullOrEmpty(req.UserId))
        {
            var user = await _userRepository.GetUserByIdAsync(req.UserId);
            if (user == null)
            {
                throw new NotFoundException($"User with Id '{req.UserId}' was not found.");
            }
        }
        
        _mapper.Map(req, exist);

        var updated = await _repository.UpdateAsync(exist, cancellationToken);
        return _mapper.Map<WishlistResponse>(updated);
    }

    public async Task<bool> DeleteAsynce(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            throw new ValidationException(new List<string> { "Id must be greater than zero." });
        }

        var existing = await _repository.GetByIdAsync(id, cancellationToken);
        if (existing == null)
        {
            throw new NotFoundException($"Wishlist with ID {id} not found.");
        }
        
        return await _repository.DeleteAsync(existing, cancellationToken);
    }

    public async Task<bool> RemoveByUserAndProductAsync(string userId, int productId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ValidationException(new List<string> { "UserId is required." });
        }

        if (productId <= 0)
        {
            throw new ValidationException(new List<string> { "ProductId must be greater than zero." });
        }

        var existing = await _repository.GetByUserAndProductAsync(userId, productId, cancellationToken);
        if (existing == null)
        {
            throw new NotFoundException($"Product with ID {productId} is not in user's wishlist.");
        }

        return await _repository.DeleteAsync(existing, cancellationToken);
    }
    
}