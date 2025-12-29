using SavFrontend.Models;

namespace SavFrontend.Services
{
	public interface IClientService
	{
		Task<IEnumerable<ClientDto>> GetClients();
		Task<ClientDto> GetClient(int id);
		Task<HttpResponseMessage> UpdateClient(ClientDto UpdatedClient);
		Task<HttpResponseMessage> CreateClient(ClientDto NewClient);

		Task DeleteClient(int id);
	}
}
