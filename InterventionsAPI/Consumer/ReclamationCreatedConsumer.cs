using InterventionsAPI.Data;
using InterventionsAPI.Models;
using MassTransit;
using InterventionsAPI.Events;
namespace InterventionsAPI.Consumer
{
	public class ReclamationCreatedConsumer : IConsumer<ReclamationCreatedEvent>
	{
		private readonly InterventionsDbContext _db;
		public ReclamationCreatedConsumer(InterventionsDbContext db) { _db = db; }
		public async Task Consume(ConsumeContext<ReclamationCreatedEvent> context)
		{
			var evt = context.Message;
			// Create tentative intervention (simple)
			var itv = new Intervention {  ReclamationId = evt.ReclamationId, ClientId = evt.ClientId, ProductId = evt.ProductId, Status = "Planned", ScheduledAt = DateTime.UtcNow.AddDays(2) };
			_db.Interventions.Add(itv);
			await _db.SaveChangesAsync();
		}
	}
}
