namespace SavFrontend.Models
{
	public class UserDto
	{
		public int id { get; set; }
		public string email { get; set; }
		public string? FirstName { get; set; }
		public string? LastName { get; set; }
		public List<string> roles { get; set; }
	}
}
