using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using WepApi.DTOs.ecommerce.Request;
using WepApi.DTOs.ecommerce.Response;
using WepApi.Exceptions;
using WepApi.Helpers;
using WepApi.Models;
using WepApi.Repository.ecommerce.Interface;
using WepApi.Service.ecommerce.Interface;

namespace WepApi.Service.ecommerce;

public class ProductImageService : IProductImageService
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
    private const long MaxFileSizeBytes = 5 * 1024 * 1024;

    private readonly IProductImageRepository _repository;
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;
    private readonly IWebHostEnvironment _environment;

    public ProductImageService(
        IProductImageRepository repository,
        IProductRepository productRepository,
        IMapper mapper,
        IWebHostEnvironment environment)
    {
        _repository = repository;
        _productRepository = productRepository;
        _mapper = mapper;
        _environment = environment;
    }

    public async Task<PageResult<ProductImageResponse>> GetProductImagesByPageAsync(
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (page <= 0 || pageSize <= 0)
        {
            throw new BadRequestException("Page and PageSize must be greater than zero.");
        }

        var data = await _repository.GetProductImagesByPageAsync(page, pageSize, cancellationToken);
        return new PageResult<ProductImageResponse>
        {
            PageNumber = data.PageNumber,
            PageSize = data.PageSize,
            TotalPages = data.TotalPages,
            TotalRecords = data.TotalRecords,
            Data = _mapper.Map<List<ProductImageResponse>>(data.Data)
        };
    }

    public async Task<List<ProductImageResponse>> GetProductImagesAllAsync(CancellationToken cancellationToken = default)
    {
        var data = await _repository.GetProductImagesAllAsync(cancellationToken);
        return _mapper.Map<List<ProductImageResponse>>(data);
    }

    public async Task<ProductImageResponse?> GetProductImageByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            throw new BadRequestException("ID must be greater than zero.");
        }

        var data = await _repository.GetProductImageByIdAsync(id, cancellationToken);
        return data == null ? null : _mapper.Map<ProductImageResponse>(data);
    }

    public async Task<ProductImageResponse> CreateProductImageAsync(
        ProductImageRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request == null)
        {
            throw new BadRequestException("ProductImage request cannot be null.");
        }

        if (request.ProductId <= 0)
        {
            throw new BadRequestException("ProductId must be greater than zero.");
        }

        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
        {
            throw new NotFoundException($"Product with Id '{request.ProductId}' was not found.");
        }

        string? savedImagePath = null;
        if (request.ImageUrl != null && request.ImageUrl.Length > 0)
        {
            savedImagePath = await SaveImageFileAsync(request.ImageUrl, cancellationToken);
        }

        var newProductImage = new ProductImage
        {
            ProductId = request.ProductId,
            ImageUrl = savedImagePath,
            IsPrimary = request.IsPrimary
        };

        ProductImage created;
        try
        {
            created = await _repository.CreateProductImageAsync(newProductImage, cancellationToken);
        }
        catch
        {
            if (!string.IsNullOrWhiteSpace(savedImagePath))
            {
                DeleteImageFile(savedImagePath);
            }
            throw;
        }

        var createdWithProduct = await _repository.GetProductImageByIdAsync(created.Id, cancellationToken) ?? created;
        return _mapper.Map<ProductImageResponse>(createdWithProduct);
    }

    public async Task<ProductImageResponse> UpdateProductImageAsync(
        int id,
        ProductImageRequest request,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            throw new BadRequestException("ID must be greater than zero.");
        }

        if (request == null)
        {
            throw new BadRequestException("ProductImage request cannot be null.");
        }

        if (request.ProductId <= 0)
        {
            throw new BadRequestException("ProductId must be greater than zero.");
        }

        var existingImage = await _repository.GetProductImageByIdAsync(id, cancellationToken);
        if (existingImage == null)
        {
            throw new NotFoundException($"ProductImage with Id '{id}' was not found.");
        }

        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
        {
            throw new NotFoundException($"Product with Id '{request.ProductId}' was not found.");
        }

        var oldImageUrl = existingImage.ImageUrl;
        string? newImageUrl = null;
        if (request.ImageUrl != null && request.ImageUrl.Length > 0)
        {
            newImageUrl = await SaveImageFileAsync(request.ImageUrl, cancellationToken);
            existingImage.ImageUrl = newImageUrl;
        }

        existingImage.ProductId = request.ProductId;
        existingImage.IsPrimary = request.IsPrimary;

        ProductImage updated;
        try
        {
            updated = await _repository.UpdateProductImageAsync(existingImage, cancellationToken);
        }
        catch
        {
            if (!string.IsNullOrWhiteSpace(newImageUrl))
            {
                DeleteImageFile(newImageUrl);
            }
            throw;
        }

        if (!string.IsNullOrWhiteSpace(newImageUrl) && !string.IsNullOrWhiteSpace(oldImageUrl))
        {
            DeleteImageFile(oldImageUrl);
        }

        var updatedWithProduct = await _repository.GetProductImageByIdAsync(updated.Id, cancellationToken) ?? updated;
        return _mapper.Map<ProductImageResponse>(updatedWithProduct);
    }

    public async Task<bool> DeleteProductImageAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            throw new BadRequestException("ID must be greater than zero.");
        }

        var entity = await _repository.GetProductImageByIdAsync(id, cancellationToken);
        if (entity == null)
        {
            throw new NotFoundException($"ProductImage with Id '{id}' was not found.");
        }

        var deleted = await _repository.DeleteProductImageByIdAsync(entity, cancellationToken);
        if (deleted && !string.IsNullOrWhiteSpace(entity.ImageUrl))
        {
            DeleteImageFile(entity.ImageUrl);
        }

        return deleted;
    }

    private string GetWebRootPath()
    {
        if (!string.IsNullOrWhiteSpace(_environment.WebRootPath))
        {
            return _environment.WebRootPath;
        }

        return Path.Combine(_environment.ContentRootPath, "wwwroot");
    }

    private async Task<string> SaveImageFileAsync(IFormFile file, CancellationToken cancellationToken)
    {
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            throw new BadRequestException("Invalid image extension (allowed: .jpg, .jpeg, .png, .webp).");
        }

        if (file.Length > MaxFileSizeBytes)
        {
            throw new BadRequestException("Invalid image size (max 5MB).");
        }

        var imageFolder = Path.Combine("uploads", "ProductImages");
        var uploadFolder = Path.Combine(GetWebRootPath(), imageFolder);

        if (!Directory.Exists(uploadFolder))
        {
            Directory.CreateDirectory(uploadFolder);
        }

        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadFolder, fileName);

        await using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream, cancellationToken);
        }

        return Path.Combine(imageFolder, fileName).Replace("\\", "/");
    }

    private void DeleteImageFile(string imageUrl)
    {
        try
        {
            var webRootPath = Path.GetFullPath(GetWebRootPath());
            var relativePath = imageUrl
                .TrimStart('/', '\\')
                .Replace('/', Path.DirectorySeparatorChar)
                .Replace('\\', Path.DirectorySeparatorChar);

            var filePath = Path.GetFullPath(Path.Combine(webRootPath, relativePath));
            if (!filePath.StartsWith(webRootPath, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
        catch
        {
            // Ignore file deletion errors so DB operation still succeeds
        }
    }
}
