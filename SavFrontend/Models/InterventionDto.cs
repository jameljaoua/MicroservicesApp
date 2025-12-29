namespace SavFrontend.Models;


public class InterventionDto
{
	public int InterventionId { get; set; }
	public int ReclamationId { get; set; }
	public decimal TotalAmount { get; set; }
	public string Status { get; set; } = string.Empty;
}