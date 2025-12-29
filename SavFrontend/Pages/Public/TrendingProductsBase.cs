using Microsoft.AspNetCore.Components;
using SavFrontend.Models;
using SavFrontend.Services;

namespace SavFrontend.Pages.Public
{
	public class TrendingProductsBase : ComponentBase
	{
		[Inject]

		public IProductService ProductService { get; set; }
		public IEnumerable<ProductDto> Products { get; set; }
		protected override async Task OnInitializedAsync()

		{
			Products = new List<ProductDto>();

			Products = (await ProductService.GetProducts()).ToList();

		}
	}
}
