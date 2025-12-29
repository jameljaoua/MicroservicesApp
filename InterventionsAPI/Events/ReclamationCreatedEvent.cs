namespace InterventionsAPI.Events
{
	
	public record ReclamationCreatedEvent(int ReclamationId, int ClientId, int ProductId, DateTime DateCreated);

	
}
