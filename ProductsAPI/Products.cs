using System.ComponentModel.DataAnnotations;

namespace ProductsAPI
{
	public class Products
	{
		[Key]
		public int ProductId { get; set; }
		public String Name { get; set; } = String.Empty;
		public int StockQte { get; set; }
		public double Price { get; set; }
		public int WarrantyMonths { get; set; }
		public string? PhotoPath { get; set; }

	}
}
