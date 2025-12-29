using Microsoft.AspNetCore.Components;
using SavFrontend.Models;
using SavFrontend.Services;

namespace SavFrontend.Pages.Admin.Client
{
	public class DeleteClientBase : ComponentBase
	{
		[Inject]
		public IClientService ClientService { get; set; }

		public ClientDto Client { get; set; } = new ClientDto();

		[Parameter]
		public string Id { get; set; }
		[Inject]
		public NavigationManager NavigationManager { get; set; }
		protected async override Task OnInitializedAsync()
		{
			Client = await ClientService.GetClient(int.Parse(Id));

		}
		protected async Task Delete_Click()
		{
			await ClientService.DeleteClient(Client.ClientId);
			NavigationManager.NavigateTo("/admin/Clients");

		}
	}
}
