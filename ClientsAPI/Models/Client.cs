namespace ClientsAPI.Models
{
	public class Client
	{
		public int ClientId { get; set; }
		public string Email { get; set; }
		public string FullName { get; set; }
		public int UserId { get; set; }
		public string FirstName { get; set; }
		public string LastName { get; set; }

		public ICollection<Reclamation> Reclamations { get; set; } = new List<Reclamation>();
	}
}