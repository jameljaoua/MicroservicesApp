
namespace SavFrontend.Models
{
	public class ClientDto
	{
		public int ClientId { get; set; }
		public string Email { get; set; }
		public string FullName { get; set; }
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public ICollection<ReclamationDto> Reclamations { get; set; } = new List<ReclamationDto>();

	}
}
