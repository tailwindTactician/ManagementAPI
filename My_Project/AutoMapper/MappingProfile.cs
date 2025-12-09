using AutoMapper;
using My_Project.DTO_S;
using My_Project.Entiti_s;
namespace My_Project.AutoMapper;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Category, CategoryDto>();
        CreateMap<CategoryCreateDto, Category>();

        CreateMap<Product, ProductDto>()
            .ForMember(d => d.Name, o => o.MapFrom(s => s.Category != null ? s.Category.Name : null))
            .ForMember(d => d.CategoryId, o => o.MapFrom(s => s.CategoryId));

        CreateMap<ProductDto, Product>()
            .ForMember(d => d.CategoryId, o => o.MapFrom(s => s.CategoryId));

        CreateMap<ProductCreateDto, Product>();

        CreateMap<Supplier, SupplierDto>();
        CreateMap<SupplierCreateDto, Supplier>();

        CreateMap<SupplyProduct, SupplyItemDto>()
            .ForMember(d => d.ProductId, o => o.MapFrom(s => s.ProductId))
            .ForMember(d => d.Quantity, o => o.MapFrom(s => s.Quantity));

        CreateMap<SupplyItemDto, SupplyProduct>()
            .ForMember(d => d.ProductId, o => o.MapFrom(s => s.ProductId))
            .ForMember(d => d.Quantity, o => o.MapFrom(s => s.Quantity));

        CreateMap<Supply, SupplyDto>()
            .ForMember(d => d.Items, o => o.MapFrom(s => s.SupplyProducts));

        CreateMap<SupplyCreateDto, Supply>();
    }
}