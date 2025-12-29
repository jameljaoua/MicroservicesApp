using Microsoft.AspNetCore.Components;
using SavFrontend.Models;
using SavFrontend.Services;

namespace SavFrontend.Pages.Admin.Client
{
	public class ClientListBase : ComponentBase
	{
		[Inject]

		public IClientService ClientService { get; set; }
		public IEnumerable<ClientDto> Clients { get; set; }
		protected override async Task OnInitializedAsync()

		{
			Clients = new List<ClientDto>();

			Clients = (await ClientService.GetClients()).ToList();

		}
	}
}
