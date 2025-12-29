using Microsoft.AspNetCore.Components;
using SavFrontend.Models;
using SavFrontend.Services;

namespace SavFrontend.Pages.Admin.User
{
	public class DeleteUserBase : ComponentBase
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
			User = await UserService.GetUser(int.Parse(Id));
			
		}
		protected async Task Delete_Click()
		{
			await UserService.DeleteUser(User.id);
			NavigationManager.NavigateTo("/admin/Users");

		}
	}
}
