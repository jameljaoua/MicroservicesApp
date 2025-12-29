namespace SavFrontend.Models;


public class ReclamationDto
{
	public int? ClientId { get; set; }

	public int ReclamationId { get; set; }
	public string Description { get; set; } = string.Empty;
	public string Status { get; set; } = string.Empty;
	public DateTime DateCreated { get; set; }
	public string? Priority { get; set; }
	public string? AttachedFilesUrl { get; set; }
	public ClientDto? Client { get; set; }
}