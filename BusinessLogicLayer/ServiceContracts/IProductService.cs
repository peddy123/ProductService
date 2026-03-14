using eCommerce.BusinessLogicLayer.DTO;
using eCommerce.DataAccessLayer.Entities;
using System.Linq.Expressions;

namespace eCommerce.BusinessLogicLayer.ServiceContracts
{
	public interface IProductService
	{
		Task<IEnumerable<ProductResponseDTO?>> GetAllProductsAsync();
		Task<ProductResponseDTO?> GetProductByIdAsync(Guid id);
		Task<List<ProductResponseDTO?>> GetProductsByConditionAsync(Expression<Func<Product?, bool>> predicate);
		Task<ProductResponseDTO?> AddProductAsync(ProductAddRequestDTO product);
		Task<ProductResponseDTO?> UpdateProductAsync(ProductUpdateRequestDTO product);
		Task<bool> DeleteProductAsync(Guid id);
	}
}
