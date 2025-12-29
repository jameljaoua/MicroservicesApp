using Microsoft.AspNetCore.Components;
using SavFrontend.Models;
using SavFrontend.Services;

namespace SavFrontend.Pages.Admin.Client
{
	public class CreateClientBase : ComponentBase
	{
		[Inject]
		public IClientService ClientService { get; set; }

		public ClientDto Client { get; set; } = new ClientDto();

		[Parameter]
		public string Id { get; set; }
		[Inject]
		public NavigationManager NavigationManager { get; set; }

		protected async Task HandleValidSubmit()
		{
			var result = await ClientService.CreateClient(Client);
			if (result != null)
			{
				NavigationManager.NavigateTo("/admin/Clients");
			}
		}
	}
}
