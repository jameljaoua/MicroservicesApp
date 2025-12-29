namespace ClientsAPI.Contracts
{
	public interface IUserCreated
	{
		int UserId { get; }
		string Email { get; }
		string FirstName { get; }
		string LastName { get; }
	}
}
