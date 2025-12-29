using Microsoft.AspNetCore.Components;
using SavFrontend.Models;
using SavFrontend.Services;
using SavFrontend.ViewModels;

namespace SavFrontend.Pages.Admin.Client
{
	public class EditClientBase : ComponentBase
	{
		[Inject]
		public IClientService ClientService { get; set; }

		[Inject]
		public NavigationManager NavigationManager { get; set; }

		[Parameter]
		public string Id { get; set; }

		public ClientDto Client { get; set; } = new ClientDto();
		public EditClientModel EditClientModel { get; set; } = new EditClientModel();

		protected override async Task OnInitializedAsync()
		{
			Client = await ClientService.GetClient(int.Parse(Id));

			EditClientModel = new EditClientModel
			{
				FullName = Client.FullName,
				FirstName = Client.FirstName,
				LastName = Client.LastName,
				Email = Client.Email,
				Reclamations = Client.Reclamations,
			};
		}

		protected async Task HandleValidSubmit()
		{
			Client.FirstName = EditClientModel.FirstName;
			Client.LastName = EditClientModel.LastName;
			Client.Email = EditClientModel.Email;


			var result = await ClientService.UpdateClient(Client);

			if (result != null)
			{
				NavigationManager.NavigateTo("/admin/Clients");
			}
		}


		protected async Task Delete_Click()
		{
			await ClientService.DeleteClient(Client.ClientId);
			NavigationManager.NavigateTo("/admin/Clients");
		}
	}
}
