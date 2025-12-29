using SavFrontend.Models;
using System.Net.Http.Json;

namespace SavFrontend.Services
{
	public class ClientService : IClientService
	{
		private readonly HttpClient _http;

		public ClientService(IHttpClientFactory factory)
		{
			_http = factory.CreateClient("ClientAPI");
		}

		public async Task<IEnumerable<ClientDto>> GetClients()
		{
			return await _http.GetFromJsonAsync<IEnumerable<ClientDto>>(
				"api/Client"
			) ?? Enumerable.Empty<ClientDto>();
		}
		public async Task<ClientDto> GetClient(int id)

		{

			return await _http.GetFromJsonAsync<ClientDto>($"api/Client/{id}");

		}

		public async Task<HttpResponseMessage> UpdateClient(ClientDto UpdatedClient)
		{
			return await _http.PutAsJsonAsync<ClientDto>($"api/Client/{UpdatedClient.ClientId}", UpdatedClient);
		}
		public async Task DeleteClient(int id)
		{
			await _http.DeleteAsync($"api/Client/{id}");
		}
		public async Task<HttpResponseMessage> CreateClient(ClientDto NewClient)
		{
			return await _http.PostAsJsonAsync<ClientDto>($"api/Client", NewClient);
		}
	}
}
