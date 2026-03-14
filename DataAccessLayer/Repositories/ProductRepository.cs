using eCommerce.DataAccessLayer.Context;
using eCommerce.DataAccessLayer.Contract;
using eCommerce.DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace eCommerce.DataAccessLayer.Repositories
{
	public class ProductRepository : IProductRepository
	{
		public readonly ApplicationDbContext _context;
		public ProductRepository(ApplicationDbContext context)
		{
			_context = context;
		}
		public async Task<Product?> AddProductAsync(Product product)
		{
			_context.Products.Add(product);
			await _context.SaveChangesAsync();
			return product;
		}

		public async Task<bool> DeleteProductAsync(Guid id)
		{
			Product? existingProduct = _context.Products.FirstOrDefault(p => p.ID == id);
			if (existingProduct != null) { 
				_context.Products.Remove(existingProduct);
				
				await _context.SaveChangesAsync();	
				return true;
			}
			else
			{
				return false;

			}
		}

		public async Task<IEnumerable<Product?>> GetAllProductsAsync()
		{
			return await _context.Products.ToListAsync();
		}

		public async Task<Product?> GetProductByIdAsync(Guid id)
		{
			return await _context.Products.FirstOrDefaultAsync(p => p.ID == id);	
		}

		public async Task<IEnumerable<Product?>> GetProductsByConditionAsync(Expression<Func<Product, bool>> predicate)
		{
			return await _context.Products.Where(predicate).ToListAsync();
		}

		public async Task<Product?> UpdateProductAsync(Product product)
		{
			Product? existingProduct = _context.Products.FirstOrDefault(p => p.ID == product.ID);
			if (existingProduct != null)
			{
				existingProduct.ProductName = product.ProductName;
				existingProduct.Category = product.Category;
				existingProduct.UnitPrice = product.UnitPrice;	
				existingProduct.UnitsInStock = product.UnitsInStock;
				

				await _context.SaveChangesAsync();
				return existingProduct;
			}
			else
			{
				return null;

			}
		}
	}
}
