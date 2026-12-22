using AutoMapper;
using WepApi.DTOs.ecommerce.Request;
using WepApi.DTOs.ecommerce.Response;
using WepApi.Exceptions;
using WepApi.Helpers;
using WepApi.Models;
using WepApi.Repository;
using WepApi.Repository.ecommerce.Interface;
using WepApi.Service.ecommerce.Interface;

namespace WepApi.Service.ecommerce;

public class CartService : ICartService
{
    private readonly ICartRepository _repository;
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public CartService(ICartRepository repository, IUserRepository userRepository, IMapper mapper)
    {
        _repository = repository;
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<PageResult<CartResponse>> GetByPageCartAsync(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        if (page <= 0 || pageSize <= 0)
        {
            throw new ValidationException("Page and PageSize must be greater than zero.");
        }

        var data = await _repository.GetByPageCartAsync(page, pageSize, cancellationToken);

        return new PageResult<CartResponse>
        {
            PageNumber = data.PageNumber,
            PageSize = data.PageSize,
            TotalPages = data.TotalPages,
            TotalRecords = data.TotalRecords,
            Data = _mapper.Map<List<CartResponse>>(data.Data)
        };
    }

    public async Task<List<CartResponse>> GetAllCartsAsync(CancellationToken cancellationToken = default)
    {
        var data = await _repository.GetAllCartsAsync(cancellationToken);
        return _mapper.Map<List<CartResponse>>(data);
    }

    public async Task<CartResponse> GetCartByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            throw new ValidationException("Id", "Id must be greater than zero.");
        }

        var data = await _repository.GetByIdAsync(id, cancellationToken);
        if (data == null)
        {
            throw new NotFoundException($"Cart with ID {id} not found.");
        }

        return _mapper.Map<CartResponse>(data);
    }

    public async Task<CartResponse> GetCartByUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ValidationException("UserId", "UserId is required.");
        }

        var data = await _repository.GetByUserIdAsync(userId, cancellationToken);
        if (data == null)
        {
            throw new NotFoundException($"Cart for UserId '{userId}' not found.");
        }

        return _mapper.Map<CartResponse>(data);
    }

    public async Task<CartResponse> CreateCartAsync(CartRequest req, CancellationToken cancellationToken = default)
    {
        if (req == null)
        {
            throw new BadRequestException("Request body is required.");
        }

        await ValidateUserAndUniquenessAsync(req.UserId, excludeCartId: null, cancellationToken);

        var cart = _mapper.Map<Carts>(req);
        cart.UpdatedAt = DateTime.UtcNow;

        var result = await _repository.CreateCartAsync(cart, cancellationToken);
        return _mapper.Map<CartResponse>(result);
    }

    public async Task<CartResponse> UpdateCartAsync(int id, CartRequest req, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            throw new ValidationException("Id", "Id must be greater than zero.");
        }

        if (req == null)
        {
            throw new BadRequestException("Request body is required.");
        }

        var existingCart = await _repository.GetByIdAsync(id, cancellationToken);
        if (existingCart == null)
        {
            throw new NotFoundException($"Cart with ID {id} not found.");
        }

        await ValidateUserAndUniquenessAsync(req.UserId, excludeCartId: id, cancellationToken);

        _mapper.Map(req, existingCart);
        existingCart.UpdatedAt = DateTime.UtcNow;

        var updated = await _repository.UpdateCartAsync(existingCart, cancellationToken);
        return _mapper.Map<CartResponse>(updated);
    }

    public async Task<bool> DeleteCartByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            throw new ValidationException("Id", "Id must be greater than zero.");
        }

        var existingCart = await _repository.GetByIdAsync(id, cancellationToken);
        if (existingCart == null)
        {
            throw new NotFoundException($"Cart with ID {id} not found.");
        }

        return await _repository.DeleteCartAsync(existingCart, cancellationToken);
    }

    private async Task ValidateUserAndUniquenessAsync(string? userId, int? excludeCartId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ValidationException("UserId", "UserId is required.");
        }

        var user = await _userRepository.GetUserByIdAsync(userId);
        if (user == null)
        {
            throw new NotFoundException($"User with ID '{userId}' not found.");
        }

        var existingCartForUser = await _repository.GetByUserIdAsync(userId, cancellationToken);
        if (existingCartForUser != null && (!excludeCartId.HasValue || existingCartForUser.Id != excludeCartId.Value))
        {
            throw new BadRequestException($"User '{userId}' already has a cart.");
        }
    }
}