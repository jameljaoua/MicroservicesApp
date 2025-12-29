namespace ClientsAPI.Events
{
	public record ReclamationCreatedEvent(int ReclamationId, int ClientId, int ArticleId, DateTime DateCreated);
}
