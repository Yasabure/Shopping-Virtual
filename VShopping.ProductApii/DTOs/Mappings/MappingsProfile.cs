using AutoMapper;
using VShopping.ProductApii.Models;

namespace VShopping.ProductApii.DTOs.Mappings
{
    public class MappingsProfile : Profile
    {
        public MappingsProfile()
        {
            CreateMap<Product, ProductDTO>().
                ForMember(x => x.CategoryName, opt => opt.MapFrom(src => src.Category.Name));
            CreateMap<ProductDTO, Product>();
            CreateMap<Category, CategoryDTO>().ReverseMap();
        }
    }
}
