using Microsoft.AspNetCore.Components;
using SavFrontend.Models;
using SavFrontend.Services;

namespace SavFrontend.Pages.Admin.User
{
	public class CreateUserBase : ComponentBase
	{
		[Inject]
		public IUserService UserService { get; set; }

		public UserDto User { get; set; } = new UserDto();
		
		[Parameter]
		public string Id { get; set; }
		[Inject]
		public NavigationManager NavigationManager { get; set; }
		protected async override Task OnInitializedAsync()
		{
			User = new UserDto
			{
				roles = ["Client"],
	
			};
		}
		protected async Task HandleValidSubmit()
		{
			var result = await UserService.CreateUser(User);
			if (result != null)
			{
				NavigationManager.NavigateTo("/admin/Users");
			}
		}
	}
}
