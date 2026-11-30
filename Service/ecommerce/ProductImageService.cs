using AutoMapper;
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
    private readonly IProductImageRepository _repository;
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public ProductImageService(IProductImageRepository repository, IProductRepository productRepository, IMapper mapper)
    {
        _repository = repository;
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<PageResult<ProductImageResponse>> GetProductImagesByPageAsync(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        if (page < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(page), page, "Page must be greater than or equal to 1.");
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

    public async Task<ProductImageResponse> GetProductImageByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), id, "ID must be greater than or equal to 0.");
        }
        
        var data = await _repository.GetProductImageByIdAsync(id, cancellationToken);
        return _mapper.Map<ProductImageResponse>(data);
    }

    public async Task<ProductImageResponse> CreateProductImageAsync(ProductImageRequest request, CancellationToken cancellationToken = default)
    {
        if (request == null)
        {
            throw new Exception("ProductImage cannot be null.");
        }

        string saveImagePath = null;
        if (request.ImageUrl != null && request.ImageUrl.Length > 0)
        {
            var allowExtension = new[]
            {
                ".jpg", ".jpeg", ".png", ".webp"
            };
            
            var extension = Path.GetExtension(request.ImageUrl.FileName).ToLowerInvariant();
            if (!allowExtension.Contains(extension))
            {
                throw new Exception("Invalid image extension (only .jpg .jpeg .png .webp ");
            }
            
            const long maxFileSize = 5 * 1024 * 1024;
            if (request.ImageUrl.Length > maxFileSize)
            {
                throw new Exception("Invalid logo image size");
            }
            
            var imageFolder = Path.Combine("uploads", "ProductImages");
            var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot", imageFolder);

            if (!Directory.Exists(uploadFolder))
            {
                Directory.CreateDirectory(uploadFolder);
            }

            var fileName = $"{Guid.NewGuid()}.{extension}";
            var filePath = Path.Combine(uploadFolder, fileName);
            await using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await request.ImageUrl.CopyToAsync(stream, cancellationToken);
            }
            
            saveImagePath = Path.Combine("uploads", fileName).Replace("\\","/");
        }
        
        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
        {
            throw new NotFoundException($"Product with Id '{request.ProductId}' was not found.");
        }

        var newProductImage = new ProductImage
        {
            ProductId = request.ProductId,
            ImageUrl = saveImagePath,
            IsPrimary = request.IsPrimary,
        };
        
        var result = await _repository.CreateProductImageAsync(newProductImage, cancellationToken);
        return _mapper.Map<ProductImageResponse>(result);
    }

    public async Task<ProductImageResponse> UpdateProductImageAsync(int id, ProductImageRequest request, CancellationToken cancellationToken = default)
    {
        if (request == null)
        {
            throw new Exception("ProductImage cannot be null.");
        }

        // 1. ពិនិត្យមើលថា ProductImage តាម id មានក្នុង Database ឬអត់
        var existingImage = await _repository.GetProductImageByIdAsync(id, cancellationToken);
        if (existingImage == null)
        {
            throw new NotFoundException($"ProductImage with Id '{id}' was not found.");
        }

        // 2. ពិនិត្យមើលថា ProductId មានក្នុងតារាង Products ឬអត់
        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
        {
            throw new NotFoundException($"Product with Id '{request.ProductId}' was not found.");
        }

        // 3. បើមានការ upload រូបភាពថ្មីមក ទើប validate ហើយ save រូបថ្មី; បើមិនមានទេ រក្សា ImageUrl ចាស់
        var saveImagePath = existingImage.ImageUrl;
        if (request.ImageUrl != null && request.ImageUrl.Length > 0)
        {
            var allowExtension = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var extension = Path.GetExtension(request.ImageUrl.FileName).ToLowerInvariant();

            if (!allowExtension.Contains(extension))
            {
                throw new Exception("Invalid image extension (only .jpg .jpeg .png .webp)");
            }

            const long maxFileSize = 5 * 1024 * 1024;
            if (request.ImageUrl.Length > maxFileSize)
            {
                throw new Exception("Invalid logo image size");
            }

            var imageFolder = Path.Combine("uploads", "ProductImages");
            var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", imageFolder);

            if (!Directory.Exists(uploadFolder))
            {
                Directory.CreateDirectory(uploadFolder);
            }

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadFolder, fileName);

            await using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await request.ImageUrl.CopyToAsync(stream, cancellationToken);
            }

            saveImagePath = Path.Combine(imageFolder, fileName).Replace("\\", "/");

            // លុបរូបភាពចាស់ចេញពី wwwroot បើមាន
            if (!string.IsNullOrWhiteSpace(existingImage.ImageUrl))
            {
                var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", existingImage.ImageUrl.Replace("/", Path.DirectorySeparatorChar.ToString()));
                if (File.Exists(oldFilePath))
                {
                    File.Delete(oldFilePath);
                }
            }
        }

        // 4. Update fields លើ existingImage
        existingImage.ProductId = request.ProductId;
        existingImage.ImageUrl = saveImagePath;
        existingImage.IsPrimary = request.IsPrimary;

        var updated = await _repository.UpdateProductImageAsync(existingImage, cancellationToken);
        return _mapper.Map<ProductImageResponse>(updated);
    }

    public async Task<bool> DeleteProductImageAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetProductImageByIdAsync(id, cancellationToken);
        if (entity == null)
        {
            throw new NotFoundException($"ProductImage with Id '{id}' was not found.");
        }

        if (!string.IsNullOrWhiteSpace(entity.ImageUrl))
        {
            var relativePath = entity.ImageUrl
                .TrimStart('/', '\\')
                .Replace('/', Path.DirectorySeparatorChar)
                .Replace('\\', Path.DirectorySeparatorChar);

            var imageFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", relativePath);
            if (File.Exists(imageFilePath))
            {
                try
                {
                    File.Delete(imageFilePath);
                }
                catch
                {
                    // Ignore file deletion errors so DB deletion still proceeds
                }
            }
        }

        await _repository.DeleteProductImageByIdAsync(entity, cancellationToken);
        return true;
    }
}