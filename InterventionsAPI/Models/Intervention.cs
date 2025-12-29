namespace InterventionsAPI.Models
{
	public class Intervention
	{
		public int InterventionId { get; set; }
		public int ReclamationId { get; set; }
		public int ProductId { get; set; }
		public int ClientId { get; set; }
		public DateTime ScheduledAt { get; set; }
		public decimal PartsCost { get; set; }
		public decimal LaborHours { get; set; }
		public decimal LaborRate { get; set; }
		public bool IsUnderWarranty { get; set; }
		public decimal TotalAmount { get; set; }
		public string Status { get; set; }
	}
}
