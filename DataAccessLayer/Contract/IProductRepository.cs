using eCommerce.DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace eCommerce.DataAccessLayer.Contract
{
	public	interface IProductRepository
	{
		Task<IEnumerable<Product?>> GetAllProductsAsync();
		Task<Product?> GetProductByIdAsync(Guid id);
		Task<IEnumerable<Product?>> GetProductsByConditionAsync(Expression<Func<Product?, bool>> predicate);
		Task<Product?> AddProductAsync(Product product);
		Task<Product?> UpdateProductAsync(Product product);
		Task<bool> DeleteProductAsync(Guid id);

	}
}
