
using eCommerce.BusinessLogicLayer.DTO;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCommerce.BusinessLogicLayer.Validators
{
	public class ProductAddRequestValidator 
		: AbstractValidator<ProductAddRequestDTO>
	{
		public ProductAddRequestValidator()
		{
			RuleFor(x => x.ProductName).NotEmpty().WithMessage("Provide Name");
			RuleFor(x => x.CategoryOptions).NotEmpty()
				.IsInEnum().WithMessage("Category should be nonempty and valid");
			RuleFor(x => x.UnitPrice).InclusiveBetween(0, double.MaxValue).WithMessage("Unit Price Should be positive");
			RuleFor(x => x.UnitinStock).InclusiveBetween(0, int.MaxValue).WithMessage("Unit in stock Should be positive"); ;
		}
	}
}
