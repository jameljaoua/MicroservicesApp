namespace InterventionsAPI.Events
{
	public record InterventionCompletedEvent(int InterventionId, decimal TotalAmount);
}
