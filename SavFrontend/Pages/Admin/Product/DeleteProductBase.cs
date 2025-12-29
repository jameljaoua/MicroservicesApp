using Microsoft.AspNetCore.Components;
using SavFrontend.Models;
using SavFrontend.Services;

namespace SavFrontend.Pages.Admin.Product
{
	public class DeleteProductBase : ComponentBase
	{
		[Inject]
		public IProductService ProductService { get; set; }

		public ProductDto Product { get; set; } = new ProductDto();

		[Parameter]
		public string Id { get; set; }
		[Inject]
		public NavigationManager NavigationManager { get; set; }
		protected async override Task OnInitializedAsync()
		{
			Product = await ProductService.GetProduct(int.Parse(Id));
			
		}
		protected async Task Delete_Click()
		{
			await ProductService.DeleteProduct(Product.ProductId);
			NavigationManager.NavigateTo("/admin/Products");

		}
	}
}
