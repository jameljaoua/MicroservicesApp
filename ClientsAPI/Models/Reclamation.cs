namespace ClientsAPI.Models
{
	public class Reclamation
	{
		public  int ReclamationId { get; set; }
		public int? ClientId { get; set; }
		public int ProductId { get; set; }
		public string Description { get; set; }
		public DateTime DateCreated { get; set; }
		public string Status { get; set; }
		public string? Priority { get; set; }
		public string? AttachedFilesUrl { get; set; }
		public Client? Client { get; set; }
	}
}