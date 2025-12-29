namespace ClientsAPI.Dtos
{
	public class ReclamationDto
	{
		public int ReclamationId { get; set; }
		public int ClientId { get; set; }
		public int ProductId { get; set; }
		public string Description { get; set; } = null!;
		public DateTime DateCreated { get; set; }
		public string Status { get; set; } = null!;
	}
}
