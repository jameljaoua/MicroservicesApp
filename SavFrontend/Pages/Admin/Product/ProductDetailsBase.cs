using Microsoft.AspNetCore.Components;
using SavFrontend.Models;
using SavFrontend.Services;

namespace SavFrontend.Pages.Admin.Product
{
	public class ProductDetailsBase : ComponentBase
	{

		public ProductDto Product { get; set; } = new ProductDto();

		[Inject]

		public IProductService ProductService { get; set; }

		[Parameter]

		public string Id { get; set; }
		protected async override Task OnInitializedAsync()

		{

			Product = await ProductService.GetProduct(int.Parse(Id));

		}
	}
}
