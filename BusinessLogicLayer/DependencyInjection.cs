using ecommerce.BusinessLogicLayer.Mappers;
using Microsoft.Extensions.DependencyInjection;
using AutoMapper;
using eCommerce.BusinessLogicLayer.DTO;
using eCommerce.BusinessLogicLayer.Mappers;
using eCommerce.DataAccessLayer.Entities;
using eCommerce.BusinessLogicLayer.ServiceContracts;
using FluentValidation;


namespace eCommerce.ProductService.BusinessLogicLayer
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddBusinessLogicLayer(this IServiceCollection services)
		{
			services.AddAutoMapper(cfg => cfg.AddProfile<ProductAddReuestToProductMapper>());
			services.AddAutoMapper(cfg => cfg.AddProfile<ProductUpdateRequestToProduct>());
			services.AddAutoMapper(cfg => cfg.AddProfile<ProductToProductResponse>());
			services.AddValidatorsFromAssemblyContaining<ProductAddRequestDTO>();
			//services.AddAutoMapper(typeof(Product).Assembly);
			services.AddScoped<IProductService, eCommerec.BusinessLogicLayer.Services.ProductService>();
			return services;

		}
	}
}
