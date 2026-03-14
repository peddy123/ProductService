using eCommerce.DataAccessLayer.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using eCommerce.DataAccessLayer.Contract;
using eCommerce.DataAccessLayer.Repositories;


namespace eCommerce.ProductService.DataAccessLayer
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddDataAccessLayer(this IServiceCollection services, IConfiguration configuration)
		{
			services.AddDbContext<ApplicationDbContext>(options =>
			{
				options.UseMySQL
				(configuration.GetConnectionString("ConnectionString_MySSQL")!);
			});	
			services.AddScoped<IProductRepository, ProductRepository>();
			return services;
		}
	}
}
