namespace ClientsAPI.Dtos
{
	public class CreateClientDto
	{
		public int UserId { get; set; }
		public string Email { get; set; }
		public string FirstName { get; set; }
		public string LastName { get; set; }
	}

}
