namespace ClientsAPI.Dtos
{
	public class CreateReclamationDto
	{
		public int ReclamationId { get; set; }

		public int ClientId { get; set; }
		public int ProductId { get; set; }
		public string Description { get; set; } = null!;
		public string Status { get; set; } = "Ouverte";

	}
}
