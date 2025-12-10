using AutoMapper;
using My_Project.DTO_S;
using My_Project.Entiti_s;

namespace Inventory.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<CategoryCreateDto, Category>();
            CreateMap<Category, CategoryDto>();

            CreateMap<ProductCreateDto, Product>();
            CreateMap<Product, ProductDto>();

            CreateMap<SupplierCreateDto, Supplier>();
            CreateMap<Supplier, SupplierDto>();

            CreateMap<SupplyItemDto, SupplyProduct>()
                .ForMember(d => d.ProductId, opt => opt.MapFrom(s => s.ProductId))
                .ForMember(d => d.Quantity, opt => opt.MapFrom(s => s.Quantity));

            CreateMap<SupplyProduct, SupplyItemDto>()
                .ForMember(d => d.ProductId, opt => opt.MapFrom(s => s.ProductId))
                .ForMember(d => d.Quantity, opt => opt.MapFrom(s => s.Quantity));

            CreateMap<Supply, SupplyDto>()
                .ForMember(d => d.Items, opt => opt.MapFrom(s => s.SupplyProducts));
        }
    }
}