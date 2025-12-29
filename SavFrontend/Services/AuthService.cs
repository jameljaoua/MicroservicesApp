namespace SavFrontend.Services;


public class AuthService
{
	public string? Token { get; private set; }
	public string? Role { get; private set; }
	public int UserId { get; set; }


	public void Login(string token, string role)
	{
		Token = token;
		Role = role;
	}
}