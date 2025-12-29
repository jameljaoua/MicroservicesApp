using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace SavFrontend.ViewModels
{
	public class EditUserModel
	{
		public int id { get; set; }

		[Required]
		[MinLength(2)]
		[MaxLength(30)]
		public string FirstName { get; set; }

		[Required]
		[MinLength(2)]
		[MaxLength(30)]
		public string LastName { get; set; }

		[EmailAddress]
		public string Email { get; set; }

		[EmailAddress]
		[Compare("Email")]
		public string ConfirmEmail { get; set; }		
	}
}
