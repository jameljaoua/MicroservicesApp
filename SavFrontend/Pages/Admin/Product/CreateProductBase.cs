using Microsoft.AspNetCore.Components;
using SavFrontend.Models;
using SavFrontend.Services;

namespace SavFrontend.Pages.Admin.Product
{
	public class CreateProductBase : ComponentBase
	{
		[Inject]
		public IProductService ProductService { get; set; }

		public ProductDto Product { get; set; } = new ProductDto();
		
		[Parameter]
		public string Id { get; set; }
		[Inject]
		public NavigationManager NavigationManager { get; set; }
		
		protected async Task HandleValidSubmit()
		{
			var result = await ProductService.CreateProduct(Product);
			if (result != null)
			{
				NavigationManager.NavigateTo("/admin/Products");
			}
		}
	}
}
