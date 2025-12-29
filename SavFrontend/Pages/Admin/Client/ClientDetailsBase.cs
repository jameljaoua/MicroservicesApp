using Microsoft.AspNetCore.Components;
using SavFrontend.Models;
using SavFrontend.Services;

namespace SavFrontend.Pages.Admin.Client
{
	public class ClientDetailsBase : ComponentBase
	{

		public ClientDto Client { get; set; } = new ClientDto();

		[Inject]

		public IClientService ClientService { get; set; }

		[Parameter]

		public string Id { get; set; }
		protected async override Task OnInitializedAsync()

		{

			Client = await ClientService.GetClient(int.Parse(Id));

		}
	}
}