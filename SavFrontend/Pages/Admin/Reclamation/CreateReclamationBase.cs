using Microsoft.AspNetCore.Components;
using SavFrontend.Models;
using SavFrontend.Services;

namespace SavFrontend.Pages.Admin.Reclamation
{
	public class CreateReclamationBase : ComponentBase
	{
		[Inject]
		public IReclamationService ReclamationService { get; set; }

		public ReclamationDto Reclamation { get; set; } = new ReclamationDto();
		[Inject]
		public IClientService ClientService { get; set; }

		public List<ClientDto> Client { get; set; } = new List<ClientDto>();
		public string ClientId { get; set; }

		[Parameter]
		public string Id { get; set; }
		[Inject]
		public NavigationManager NavigationManager { get; set; }
		protected async override Task OnInitializedAsync()
		{
			Reclamation = new ReclamationDto
			{
				ClientId = 1,
				DateCreated = DateTime.Now,
				AttachedFilesUrl = "images/nophoto.jpg"
			};
			Client = (await ClientService.GetClients()).ToList();
			ClientId = Reclamation.ClientId.ToString();
		}
		protected async Task HandleValidSubmit()
		{
			Reclamation.ClientId = int.Parse(ClientId);
			var result = await ReclamationService.CreateReclamation(Reclamation);
			if (result != null)
			{
				NavigationManager.NavigateTo("/admin/Products");
			}
		}
	}
}
