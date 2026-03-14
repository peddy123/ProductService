using AutoMapper;
using eCommerce.BusinessLogicLayer.DTO;
using eCommerce.DataAccessLayer.Entities;

namespace ecommerce.BusinessLogicLayer.Mappers
{
	public class ProductToProductResponse : Profile
	{
		public ProductToProductResponse()
		{
			CreateMap<Product, ProductResponseDTO>()
				.ForMember(dest => dest.ID, opt => opt.MapFrom(src => src.ID))
				.ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.ProductName))
				.ForMember(dest => dest.CategoryOptions, opt => opt.MapFrom(src => src.Category))
				.ForMember(dest => dest.UnitPrice, opt => opt.MapFrom(src => src.UnitPrice))
				.ForMember(dest => dest.UnitinStock, opt => opt.MapFrom(src => src.UnitsInStock));
		}
	}
}
