using AutoMapper;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Shared.DTOs.ProductDTOs;

namespace E_Commerce.Services.MappingProfiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile() {
            CreateMap<ProductBrand, BrandDTO>();
            CreateMap<Product, ProductDTO>()
                .ForMember(D => D.ProductType, opt => opt.MapFrom(src => src.ProductType.Name))
                .ForMember(D => D.ProductBrand, opt => opt.MapFrom(src => src.ProductBrand.Name))
                .ForMember(D => D.PictureUrl, opt => opt.MapFrom<ProductPrictureUrlResolver>());

            CreateMap<ProductType, TypeDTO>();
        }

    }
}
