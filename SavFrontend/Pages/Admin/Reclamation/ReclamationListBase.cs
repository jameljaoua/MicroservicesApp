using Microsoft.AspNetCore.Components;
using SavFrontend.Models;
using SavFrontend.Services;

namespace SavFrontend.Pages.Admin.Reclamation
{
	public class ReclamationListBase : ComponentBase
	{
		[Inject]

		public IReclamationService ReclamationService { get; set; }
		public IEnumerable<ReclamationDto> Reclamations { get; set; }
		protected override async Task OnInitializedAsync()

		{
			Reclamations = new List<ReclamationDto>();

			Reclamations = (await ReclamationService.GetReclamations()).ToList();

		}
	}
}
