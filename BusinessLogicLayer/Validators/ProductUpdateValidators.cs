using eCommerce.BusinessLogicLayer.DTO;
using FluentValidation;

namespace BusinessLogicLayer.Validators
{
	public class ProductUpdateValidators :AbstractValidator<ProductUpdateRequestDTO>
	{
		public ProductUpdateValidators()
		{
			RuleFor(x => x.ID).NotEmpty();
			RuleFor(x => x.ProductName).NotEmpty().WithMessage("Provide Name");
			RuleFor(x => x.CategoryOptions).NotEmpty()
				.IsInEnum().WithMessage("Category should be nonempty and valid");
			RuleFor(x => x.UnitPrice).InclusiveBetween(0, double.MaxValue).WithMessage("Unit Price Should be positive");
			RuleFor(x => x.UnitinStock).InclusiveBetween(0, int.MaxValue).WithMessage("Unit in stock Should be positive"); ;
		}
	}
}
