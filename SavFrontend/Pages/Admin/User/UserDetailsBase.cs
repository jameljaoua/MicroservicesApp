using Microsoft.AspNetCore.Components;
using SavFrontend.Models;
using SavFrontend.Services;

namespace SavFrontend.Pages.Admin.User
{
	public class UserDetailsBase : ComponentBase
	{

		public UserDto User { get; set; } = new UserDto();

		[Inject]

		public IUserService UserService { get; set; }

		[Parameter]

		public string Id { get; set; }
		protected async override Task OnInitializedAsync()

		{

			User = await UserService.GetUser(int.Parse(Id));

		}
	}
}
