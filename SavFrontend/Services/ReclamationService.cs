using SavFrontend.Models;
using System.Net.Http.Json;

namespace SavFrontend.Services
{
	public class ReclamationService : IReclamationService
	{
		private readonly HttpClient _http;

		public ReclamationService(IHttpClientFactory factory)
		{
			_http = factory.CreateClient("ClientAPI");
		}

		public async Task<IEnumerable<ReclamationDto>> GetReclamations()
		{
			return await _http.GetFromJsonAsync<IEnumerable<ReclamationDto>>(
				"api/Reclamation"
			) ?? Enumerable.Empty<ReclamationDto>();
		}

		public async Task<HttpResponseMessage> CreateReclamation(ReclamationDto NewReclamation)
		{
			return await _http.PostAsJsonAsync<ReclamationDto>($"api/Reclamation", NewReclamation);
		}
	}
}
