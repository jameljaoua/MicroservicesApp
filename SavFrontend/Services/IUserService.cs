using SavFrontend.Models;

namespace SavFrontend.Services
{
	public interface IUserService
	{
		Task<IEnumerable<UserDto>> GetUsers();
		Task<UserDto> GetUser(int id);
		Task<HttpResponseMessage> UpdateUser(UserDto UpdatedUser);
		Task<HttpResponseMessage> CreateUser(UserDto NewUser);

		Task DeleteUser(int id);



	}
}
