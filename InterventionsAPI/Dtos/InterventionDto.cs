namespace InterventionsAPI.Dtos
{
	public class InterventionDto
	{
		public int InterventionId { get; set; }
		public int ReclamationId { get; set; }
		public int ClientId { get; set; }
		public int ProductId { get; set; }
		public DateTime ScheduledAt { get; set; }
		public decimal TotalAmount { get; set; }
		public string Status { get; set; } = null!;
	}
}
