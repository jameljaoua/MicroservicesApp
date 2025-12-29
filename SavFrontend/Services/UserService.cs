using SavFrontend.Models;
using System.Net.Http;
using System.Net.Http.Json;

namespace SavFrontend.Services
{
    public class UserService : IUserService
    {
		private readonly HttpClient _http;

		public UserService(IHttpClientFactory factory)
		{
			_http = factory.CreateClient("AuthAPI");
		}

		public async Task<IEnumerable<UserDto>> GetUsers()
        {
            return await _http.GetFromJsonAsync<IEnumerable<UserDto>>(
                "api/Auth/users"
            ) ?? Enumerable.Empty<UserDto>();
        }
		public async Task<UserDto> GetUser(int id)

		{

			return await _http.GetFromJsonAsync<UserDto>($"api/Auth/users/{id}");

		}
		public async Task<HttpResponseMessage> UpdateUser(UserDto UpdatedUser)
		{
			return await _http.PutAsJsonAsync<UserDto>($"api/Auth/{UpdatedUser.id}", UpdatedUser);
		}
		public async Task DeleteUser(int id)
		{
			await _http.DeleteAsync($"api/Auth/{id}");
		}
		public async Task<HttpResponseMessage> CreateUser(UserDto NewUser)
		{
			return await _http.PostAsJsonAsync<UserDto>($"api/Auth/add-user", NewUser);
		}
	}
}
