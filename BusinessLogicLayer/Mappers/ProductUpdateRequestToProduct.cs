using AutoMapper;
using eCommerce.BusinessLogicLayer.DTO;
using eCommerce.DataAccessLayer.Entities;

namespace eCommerce.BusinessLogicLayer.Mappers
{
	public class ProductUpdateRequestToProduct : Profile
	{
		public ProductUpdateRequestToProduct()
		{
			CreateMap<ProductUpdateRequestDTO, Product>()
				.ForMember(dest => dest.ID, opt => opt.MapFrom(src => src.ID))
				.ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.ProductName))
				.ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.CategoryOptions))
				.ForMember(dest => dest.UnitPrice, opt => opt.MapFrom(src => src.UnitPrice))
				.ForMember(dest => dest.UnitsInStock, opt => opt.MapFrom(src => src.UnitinStock));

		}
	}
}
