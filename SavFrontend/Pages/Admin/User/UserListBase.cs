using Microsoft.AspNetCore.Components;
using SavFrontend.Models;
using SavFrontend.Services;

namespace SavFrontend.Pages.Admin.User
{
	public class UserListBase : ComponentBase
	{
		[Inject]

		public IUserService UserService { get; set; }
		public IEnumerable<UserDto> Users { get; set; }
		protected override async Task OnInitializedAsync()

		{
			Users = new List<UserDto>();

			Users = (await UserService.GetUsers()).ToList();

		}
	}
}
