using eCommerce.BusinessLogicLayer.DTO;
using eCommerce.BusinessLogicLayer.ServiceContracts;
using eCommerce.BusinessLogicLayer.Validators;
using eCommerce.DataAccessLayer.Entities;
using FluentValidation;
using FluentValidation.Results;
using System.Linq.Expressions;

namespace ProductService.API.APIEndPoints
{
	public static class ProductApiEndPoint
	{
		public static IEndpointRouteBuilder MapProductApiEndPoints(this IEndpointRouteBuilder app)
		{
			app.MapGet("/api/products", async (IProductService productService) => {
				var products = await productService.GetAllProductsAsync();
				return Results.Ok(products);

			});

			app.MapGet("/api/products/{ID:guid}", async (IProductService productService, Guid ID) => {
				var products = await productService.GetProductByIdAsync(ID);
				return Results.Ok(products);

			});

			app.MapGet("/api/products/{Predicate}", async (IProductService productService, string Predicate) =>
			{
				var productsByName = await productService.GetProductsByConditionAsync(x => x.ProductName.Contains(Predicate));
				//return Results.Ok(products);

				var productsByCategory = await productService.GetProductsByConditionAsync(x => x.Category.Contains(Predicate));
				
				var products = productsByName.Union(productsByCategory);
				return Results.Ok(products);

			});

			app.MapPost("/api/products", async (IProductService service
					, IValidator<ProductAddRequestDTO> addValidator
					, ProductAddRequestDTO productaddRequest) =>
			{
				ValidationResult validationResult = await addValidator.ValidateAsync(productaddRequest);
				if (!validationResult.IsValid)
				{
					var errors = 
					validationResult.Errors.GroupBy(x =>x.PropertyName)
					.ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

					return Results.ValidationProblem(errors);
				}
				var product = await service.AddProductAsync(productaddRequest);
				if (product != null)
				{
					return Results.Created(product.ID.ToString(), product);
				}
				else
				{
					return Results.BadRequest("Failed to create product.");

				}

			});

			app.MapPut("/api/products", async (IProductService service
					, IValidator<ProductUpdateRequestDTO> updateValidator
					, ProductUpdateRequestDTO productUpdateRequest) =>
			{
				ValidationResult validationResult = await updateValidator.ValidateAsync(productUpdateRequest);
				if (!validationResult.IsValid)
				{
					var errors =
					validationResult.Errors.GroupBy(x => x.PropertyName)
					.ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

					return Results.ValidationProblem(errors);
				}
				var existingProduct = await service.GetProductByIdAsync(productUpdateRequest.ID);
				if (existingProduct == null)
				{
					return Results.NotFound($"Product with ID {productUpdateRequest.ID} not found.");
				}

				var product = await service.UpdateProductAsync(productUpdateRequest);
				if (product != null)
				{
					return Results.Ok(product);
				}
				else
				{
					//return Results.BadRequest("Failed to update product.");
					return Results.Problem("Failed to update product.");

				}
			});

			app.MapDelete("/api/products/{id:guid}",  async(IProductService service
				,Guid id
				) =>
			{
				var existingProduct = await service.GetProductByIdAsync(id);
				if (existingProduct == null)
				{
					return false;
				}
				var isDeleted = await service.DeleteProductAsync(id);
				return isDeleted;
			});

			return app;
		}
	}
}
