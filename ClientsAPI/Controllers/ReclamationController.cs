using ClientsAPI.Data;
using ClientsAPI.Dtos;
using ClientsAPI.Models;
using MassTransit;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClientsAPI.Events;
namespace ClientsAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ReclamationController : ControllerBase
	{
		private readonly ClientsDbContext _db;
		private readonly IPublishEndpoint _publisher;
		public ReclamationController(ClientsDbContext db, IPublishEndpoint publisher)
		{
			_db = db; _publisher = publisher;
		}
		// GET: api/Reclamations
		[HttpGet]
		public async Task<ActionResult<IEnumerable<Reclamation>>> GetReclamations()
		{
			return await _db.Reclamations.ToListAsync();
		}
		

		[HttpPost]
		public async Task<IActionResult> Create(CreateReclamationDto dto)
		{
			var existsClient = await _db.Clients.FindAsync(dto.ClientId);
			if (existsClient == null) return BadRequest("Client introuvable");


			var r = new Reclamation
			{
				ReclamationId = dto.ReclamationId,
				ClientId = dto.ClientId,
				ProductId = dto.ProductId,
				Description = dto.Description,
				DateCreated = DateTime.UtcNow,
				Status = "New"
			}; 


			_db.Reclamations.Add(r);
			await _db.SaveChangesAsync();


			await _publisher.Publish(new ReclamationCreatedEvent(r.ReclamationId, r.ClientId!.Value, r.ProductId, r.DateCreated));


			var result = new ReclamationDto { ReclamationId = r.ReclamationId, ClientId = r.ClientId!.Value, ProductId = r.ProductId, Description = r.Description, DateCreated = r.DateCreated, Status = r.Status };
			return CreatedAtAction(nameof(GetById), new { id = r.ReclamationId }, result);
		}
	
		[HttpGet("{id}")]
		public async Task<IActionResult> GetById(int id)
		{
			var r = await _db.Reclamations.FindAsync(id);
			if (r == null) return NotFound();
			return Ok(new ReclamationDto { ReclamationId = r.ReclamationId, ClientId = r.ClientId!.Value, ProductId = r.ProductId, Description = r.Description, DateCreated = r.DateCreated, Status = r.Status });
		}
		[HttpGet("by-client/{clientId}")]
		public async Task<IActionResult> GetByClient(int clientId)
		{
			var list = await _db.Reclamations.Where(r => r.ClientId == clientId).ToListAsync();
			var dto = list.Select(r => new ReclamationDto { ReclamationId = r.ReclamationId, ClientId = r.ClientId!.Value, ProductId = r.ProductId, Description = r.Description, DateCreated = r.DateCreated, Status = r.Status });
			return Ok(dto);
		}
	}
}
