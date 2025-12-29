using SavFrontend.Models;

namespace SavFrontend.Services
{
	public interface IReclamationService
	{

		Task<IEnumerable<ReclamationDto>> GetReclamations();
		Task<HttpResponseMessage> CreateReclamation(ReclamationDto NewClient);

	}
}
