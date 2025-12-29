using ClientsAPI.Contracts;
using ClientsAPI.Data;
using ClientsAPI.Models;
using MassTransit;

namespace ClientsAPI.Consumer
{
	public class UserCreatedConsumer : IConsumer<IUserCreated>
	{
		private readonly ClientsDbContext _context;
		public UserCreatedConsumer(ClientsDbContext context) => _context = context;

		public async Task Consume(ConsumeContext<IUserCreated> context)
		{
			var msg = context.Message;
			var client = new Client
			{
				UserId = msg.UserId,
				Email = msg.Email,
				FirstName = msg.FirstName,
				LastName = msg.LastName,
				FullName = $"{msg.FirstName} {msg.LastName}"
			};
			_context.Clients.Add(client);
			await _context.SaveChangesAsync();
		}
	}
}
