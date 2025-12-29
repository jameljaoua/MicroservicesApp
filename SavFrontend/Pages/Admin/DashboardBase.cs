using Microsoft.AspNetCore.Components;
using SavFrontend.Models;
using SavFrontend.Services;

namespace SavFrontend.Pages.Admin
{
	public class DashboardBase : ComponentBase
	{
		[Inject] public IUserService UserService { get; set; }
		[Inject] public IProductService ProductService { get; set; }
		[Inject] public IClientService ClientService { get; set; }
		[Inject] public IReclamationService  ReclamationService { get; set; }

		public IEnumerable<UserDto> Users { get; set; } = new List<UserDto>();
		public IEnumerable<ProductDto> Products { get; set; } = new List<ProductDto>();
		public IEnumerable<ClientDto> Clients { get; set; } = new List<ClientDto>();
		public IEnumerable<ReclamationDto> Reclamations { get; set; } = new List<ReclamationDto>();

		protected override async Task OnInitializedAsync()
		{
			Users = await UserService.GetUsers();
			Products = await ProductService.GetProducts();
			Clients = await ClientService.GetClients();
			Reclamations = await ReclamationService.GetReclamations();
		}
	}
}
