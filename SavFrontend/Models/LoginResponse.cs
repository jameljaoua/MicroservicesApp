namespace SavFrontend.Models
{
	public class LoginResponse
	{
		public string accessToken { get; set; }
		public UserDto user { get; set; }
	}
}
