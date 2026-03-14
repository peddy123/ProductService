using AutoMapper;
using eCommerce.BusinessLogicLayer.DTO;
using eCommerce.BusinessLogicLayer.ServiceContracts;
using eCommerce.DataAccessLayer.Contract;
using eCommerce.DataAccessLayer.Entities;
using FluentValidation;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace eCommerec.BusinessLogicLayer.Services
{
	public class ProductService : IProductService
	{
		private readonly IProductRepository _productRepository;
		private readonly IValidator<ProductAddRequestDTO> _addValidator;
		private readonly IValidator<ProductUpdateRequestDTO> _updateValidator;
		private readonly IMapper _mapper;

		public ProductService(IProductRepository productRepository
			, IValidator<ProductAddRequestDTO> addValidator
			, IValidator<ProductUpdateRequestDTO> updatevalidator
			, IMapper mapper)
		{
			_productRepository = productRepository;
			_addValidator = addValidator;
			_updateValidator = updatevalidator;
			_mapper = mapper;

		}

		public async Task<ProductResponseDTO?> AddProductAsync(ProductAddRequestDTO product)
		{
			if (product == null)
			{
				throw new ArgumentNullException(nameof(product));
			}
			 ValidationResult validationResult = await _addValidator.ValidateAsync(product);
			if (!validationResult.IsValid) {
				
				string errors = string.Join(",", validationResult.Errors.Select(temp => temp.ErrorMessage));
				throw new Exception(errors);
			}
			var productEntity = _mapper.Map<Product>(product);
			var addedProduct = await _productRepository.AddProductAsync(productEntity);
			if (addedProduct == null)
			{
				return null;
			}
			return _mapper.Map<ProductResponseDTO>(addedProduct);
		}

		public async Task<bool> DeleteProductAsync(Guid id)
		{
			if (id == Guid.Empty)
			{
				throw new ArgumentException("Id cannot be empty", nameof(id));
			}
			var existingProduct = await _productRepository.GetProductByIdAsync(id);
			if (existingProduct == null)
			{
				return false;
			}
			else
			{
				var result = await _productRepository.DeleteProductAsync(id);
				return result;
			}
		}

		public async Task<IEnumerable<ProductResponseDTO?>> GetAllProductsAsync()
		{
			var product = await _productRepository.GetAllProductsAsync();
			if (product == null)
			{
				return null;
			}

			return _mapper.Map<List<ProductResponseDTO?>>(product);
		}

		public async Task<ProductResponseDTO?> GetProductByIdAsync(Guid id)
		{
			var product = await _productRepository.GetProductByIdAsync(id);
			if (product == null)
			{
				return null;
			}

			return _mapper.Map<ProductResponseDTO?>(product);
		}

		public async Task<List<ProductResponseDTO?>> GetProductsByConditionAsync(Expression<Func<Product?, bool>> predicate)
		{
			var product = await _productRepository.GetProductsByConditionAsync(predicate);
			if (product == null) {
				return null;
			}

			return  _mapper.Map<List<ProductResponseDTO?>>(product);
			
		}

		public async Task<ProductResponseDTO?> UpdateProductAsync(ProductUpdateRequestDTO product)
		{
			if (product == null)
			{
				return null;
			}
			//// check product exist or not
			var existingProduct = await _productRepository.GetProductByIdAsync(product.ID);
			if (existingProduct == null)
			{
				return null;
			}
			
			ValidationResult validationResult = await _updateValidator.ValidateAsync(product);
			if (!validationResult.IsValid)
			{

				string errors = string.Join(",", validationResult.Errors.Select(temp => temp.ErrorMessage));
				throw new Exception(errors);
			}
			
			var productRequest = await _productRepository.UpdateProductAsync(_mapper.Map<Product>(product));
			if (productRequest == null)
			{
				return null;
			}
			return _mapper.Map<ProductResponseDTO?>(productRequest);
			//return null;
		}
		// Implement methods for product management here
	}

}
