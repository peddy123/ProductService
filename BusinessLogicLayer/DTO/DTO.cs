using eCommerce.BusinessLogicLayer.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCommerce.BusinessLogicLayer.DTO
{
	public record ProductAddRequestDTO(string  ProductName, CategoryOptions CategoryOptions, 
		double? UnitPrice, int? UnitinStock)
	{
		public ProductAddRequestDTO() : this(default!, default, default, default)
		{
			
		}
	}
	public record ProductUpdateRequestDTO(Guid ID, string ProductName, CategoryOptions CategoryOptions,
		double? UnitPrice, int? UnitinStock)
	{
		public ProductUpdateRequestDTO() : this(default, default!, default, default, default)
		{

		}
	}
	public record ProductResponseDTO(Guid ID, string ProductName, CategoryOptions CategoryOptions,
		double? UnitPrice, int? UnitinStock)
	{
		public ProductResponseDTO() : this(default, default!, default, default, default)
		{

		}
	}

}
