using Application.Models.DTOs.Category;
using Application.Models.DTOs.Product;
using Application.Models.VMs.Category;
using Application.Models.VMs.Product;
using AutoMapper;
using Domain.Entities;

namespace Application.Mappers
{
    public class Mapping : Profile
    {

        public Mapping()
        {

            CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.Categories, opt => opt.MapFrom(src =>
                    src.ProductCategories.Select(pc => pc.Category.Name).ToList()));

            CreateMap<Product, ProductVm>()
            .ForMember(dest => dest.Categories, opt => opt.MapFrom(src =>
            src.ProductCategories.Select(pc => pc.Category.Name).ToList()));

            CreateMap<CreateProductDto, Product>()
                .ForMember(dest => dest.ProductCategories, opt => opt.Ignore());

            CreateMap<UpdateProductDto, Product>()
             .ForMember(dest => dest.ProductCategories, opt => opt.Ignore()); 

            CreateMap<CreateCategoryDto, Category>();

            CreateMap<Category, CategoryVm>()
                .ForMember(dest => dest.SubCategories, opt => opt.MapFrom(src => src.SubCategories));

            CreateMap<UpdateCategoryDto, Category>()
                .ForMember(dest => dest.SubCategories, opt => opt.Ignore());

        }

    }
}
