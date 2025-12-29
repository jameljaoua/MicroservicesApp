using Microsoft.AspNetCore.Components;
using SavFrontend.Models;
using SavFrontend.Services;
using SavFrontend.ViewModels;

namespace SavFrontend.Pages.Admin.User
{
	public class EditUserBase : ComponentBase
	{
		[Inject]
		public IUserService UserService { get; set; }

		[Inject]
		public NavigationManager NavigationManager { get; set; }

		[Parameter]
		public string Id { get; set; }

		public UserDto User { get; set; } = new UserDto();
		public EditUserModel EditUserModel { get; set; } = new EditUserModel();

		protected override async Task OnInitializedAsync()
		{
			User = await UserService.GetUser(int.Parse(Id));

			EditUserModel = new EditUserModel
			{
				id = User.id,
				FirstName = User.FirstName,
				LastName = User.LastName,
				Email = User.email,
				ConfirmEmail = User.email
			};
		}

		protected async Task HandleValidSubmit()
		{
			User.FirstName = EditUserModel.FirstName;
			User.LastName = EditUserModel.LastName;
			User.email = EditUserModel.Email;
			
	
			var result = await UserService.UpdateUser(User);

			if (result != null)
			{
				NavigationManager.NavigateTo("/admin/Users");
			}
		}


		protected async Task Delete_Click()
		{
			await UserService.DeleteUser(User.id);
			NavigationManager.NavigateTo("/admin/Users");
		}
	}
}
