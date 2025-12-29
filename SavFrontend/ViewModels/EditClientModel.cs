using SavFrontend.Models;
using System.ComponentModel.DataAnnotations;

namespace SavFrontend.ViewModels
{
	public class EditClientModel
	{
		[EmailAddress]
		public string Email { get; set; }
		[Required]
		[MinLength(2)]
		[MaxLength(30)]
		public string FullName { get; set; }
		[Required]
		[MinLength(2)]
		[MaxLength(30)]
		public string FirstName { get; set; }

		[Required]
		[MinLength(2)]
		[MaxLength(30)]
		public string LastName { get; set; }


		public ICollection<ReclamationDto> Reclamations { get; set; } = new List<ReclamationDto>();

	}
}
