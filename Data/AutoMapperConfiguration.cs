using AutoMapper;
using WepApi.DTOs.ecommerce.Request;
using WepApi.DTOs.ecommerce.Response;
using WepApi.DTOs.Request;
using WepApi.DTOs.Response;
using WepApi.Models;
using OrderStatusHistory = WepApi.Models.OrderStatusHistory;

namespace WepApi.Data;

public class AutoMapperConfiguration : Profile
{
    public AutoMapperConfiguration()
    {
        // Auth
        CreateMap<RegisterRequest, AspNetUsers>()
            .ForMember(destination => destination.PasswordHash, options => options.Ignore());
        CreateMap<AspNetUsers, UserResponse>().ReverseMap();

        CreateMap<AspNetRoles, RoleRequest>().ReverseMap();
        CreateMap<AspNetRoles, RoleResponse>().ReverseMap();

        CreateMap<AspNetUserRoles, UserRoleRequest>().ReverseMap();
        CreateMap<AspNetUserRoles, UserRoleResponse>().ReverseMap();

        CreateMap<AspNetUserClaims, UserClaimRequest>().ReverseMap();
        CreateMap<AspNetUserClaims, UserClaimResponse>().ReverseMap();

        CreateMap<AspNetUserLogins, UserLoginRequest>().ReverseMap();
        CreateMap<AspNetUserLogins, UserLoginResponse>().ReverseMap();

        CreateMap<AspNetUserTokens, UserTokenRequest>().ReverseMap();
        CreateMap<AspNetUserTokens, UserTokenResponse>().ReverseMap();

        CreateMap<AspNetRoleClaims, RoleClaimRequest>().ReverseMap();
        CreateMap<AspNetRoleClaims, RoleClaimResponse>().ReverseMap();
        
        // Ecommerce
        CreateMap<Address,AddressRequest>().ReverseMap();
        CreateMap<Address,AddressResponse>().ReverseMap();
        
        CreateMap<CartItems,CartItemRequest>().ReverseMap();
        CreateMap<CartItems,CartItemResponse>().ReverseMap();
        
        CreateMap<Carts,CartRequest>().ReverseMap();
        CreateMap<Carts,CartResponse>().ReverseMap();
        
        CreateMap<Categories,CategoriesRequest>().ReverseMap(); 
        CreateMap<Categories,CategoriesResponse>().ReverseMap();

        CreateMap<Colors, ColorRequest>().ReverseMap();
        CreateMap<Colors, ColorResponse>().ReverseMap();

        CreateMap<ProductColors, ProductColorRequest>().ReverseMap();
        CreateMap<ProductColors, ProductColorResponse>()
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product != null ? src.Product.Name : null))
            .ForMember(dest => dest.Color, opt => opt.MapFrom(src => src.Color));
        
        CreateMap<Coupons,CouponRequest>().ReverseMap();
        CreateMap<Coupons,CouponResponse>().ReverseMap();
        
        CreateMap<CouponUsages,CouponUsageRequest>().ReverseMap();
        CreateMap<CouponUsages,CouponUsageResponse>().ReverseMap();
        
        CreateMap<OrderItems,OrderItemRequest>().ReverseMap();
        CreateMap<OrderItems,OrderItemResponse>().ReverseMap();
        
        CreateMap<Orders,OrderRequest>().ReverseMap();
        CreateMap<Orders,OrderResponse>().ReverseMap();
        
        CreateMap<OrderStatusHistory,OrderStatusHistoryRequest>().ReverseMap();
        CreateMap<OrderStatusHistory,OrderStatusHistoryResponse>().ReverseMap();
        
        CreateMap<Payments,PaymentRequest>().ReverseMap();
        CreateMap<Payments,PaymentResponse>().ReverseMap();
        
        CreateMap<ProductImage,ProductImageRequest>().ReverseMap();
        CreateMap<ProductImage, ProductImageResponse>()
            .ForMember(dest => dest.ProductResponse,
                opt => opt.MapFrom(src => src.Products))
            .AfterMap((src, dest) =>
            {
                if (dest.ProductResponse != null)
                {
                    dest.ProductResponse.ImageResponse = null;
                }
            });
        
        CreateMap<Products, ProductRequest>()
            .ForMember(dest => dest.Specifications, opt => opt.MapFrom(src => src.ProductSpecifications))
            .ReverseMap()
            .ForMember(dest => dest.ProductSpecifications, opt => opt.Ignore());
        CreateMap<Products, ProductResponse>()
            .ForMember(det => det.CategoryResponse, opt => opt.MapFrom(src => src.Category))
            .ForMember(det => det.Specifications, opt => opt.MapFrom(src => src.ProductSpecifications))
            .ForMember(det => det.ProductColors, opt => opt.MapFrom(src => src.ProductColors))
            .ForMember(det => det.ImageResponse, opt => opt.MapFrom(src =>
                src.ProductImages
                    .OrderByDescending(img => img.IsPrimary)
                    .Select(img => new ProductImageResponse
                    {
                        Id = img.Id,
                        ProductId = img.ProductId,
                        ImageUrl = img.ImageUrl,
                        IsPrimary = img.IsPrimary,
                        ProductResponse = null
                    })
                    .FirstOrDefault()));

        CreateMap<ProductSpecifications, ProductSpecificationsReqest>().ReverseMap();
        CreateMap<ProductSpecifications, ProductSpecificationsResponse>().ReverseMap();
        CreateMap<ProductSpecifications, ProductSpecificationItemRequest>().ReverseMap();
        
        CreateMap<Reviews,ReviewRequest>().ReverseMap();
        CreateMap<Reviews,ReviewResponse>().ReverseMap();
        
        CreateMap<Wishlists,WishlistRequest>().ReverseMap();
        CreateMap<Wishlists, WishlistResponse>()
            .ForMember(dest => dest.ProductResponse, opt => opt.MapFrom(src => src.Product))
            .ForMember(dest => dest.UserResponse, opt => opt.MapFrom(src => src.User))
            .ForMember(dest => dest.ProductImageUrl, opt => opt.MapFrom(src =>
                src.Product != null && src.Product.ProductImages.Any()
                    ? src.Product.ProductImages
                        .OrderByDescending(img => img.IsPrimary)
                        .Select(img => img.ImageUrl)
                        .FirstOrDefault()
                    : null));
        
        CreateMap<ProductSpecifications,ProductSpecificationsReqest>().ReverseMap();
        CreateMap<ProductSpecifications,ProductSpecificationsResponse>().ReverseMap();


    }
}