using ClientsAPI.Data;
using ClientsAPI.Dtos;
using ClientsAPI.Models;
using MassTransit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClientsAPI.Controllers
{

	[Route("api/[controller]")]
	[ApiController]
	public class ClientController : ControllerBase
	{
		private readonly ClientsDbContext _context;
		private readonly IPublishEndpoint _publishEndpoint;
		public ClientController(ClientsDbContext context, IPublishEndpoint publishEndpoint)
		{
			_context = context;
			_publishEndpoint = publishEndpoint;
		}
		
		// GET: api/Clients
		[HttpGet]
		public async Task<ActionResult<IEnumerable<Client>>> GetClients()
		{
			return await _context.Clients.ToListAsync();
		}

		// GET: api/Clients/5
		[HttpGet("{id}")]
		public async Task<ActionResult<Client>> GetClients(int id)
		{
			var clients = await _context.Clients.FindAsync(id);

			if (clients == null)
			{
				return NotFound();
			}

			return clients;
		}

		// PUT: api/Clients/5
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[HttpPut("{id}")]
		public async Task<IActionResult> PutClients(int id, Client clients)
		{
			if (id != clients.ClientId)
			{
				return BadRequest();
			}

			_context.Entry(clients).State = EntityState.Modified;

			try
			{
				await _context.SaveChangesAsync();
			}
			catch (DbUpdateConcurrencyException)
			{
				if (!CLientsExists(id))
				{
					return NotFound();
				}
				else
				{
					throw;
				}
			}

			return NoContent();
		}



		// DELETE: api/Clients/5
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteClients(int id)
		{
			var client = await _context.Clients.FindAsync(id);
			if (client == null)
			{
				return NotFound();
			}

			_context.Clients.Remove(client);
			await _context.SaveChangesAsync();

			return NoContent();
		}

		private bool CLientsExists(int id)
		{
			return _context.Clients.Any(e => e.ClientId == id);
		}

		[HttpPost]
		public async Task<IActionResult> Create(CreateClientDto dto)
		{
			var client = new Client
			{
				UserId = dto.UserId,
				Email = dto.Email,
				FirstName = dto.FirstName,
				LastName = dto.LastName,
				FullName = $"{dto.FirstName} {dto.LastName}"

			};

			_context.Clients.Add(client);
			await _context.SaveChangesAsync();

			return Ok(client);
		}
		// 🔹 GET: api/Client/{clientId}/reclamations
		[HttpGet("{clientId}/reclamations")]
		public async Task<ActionResult<List<ReclamationDto>>> GetReclamations(int clientId)
		{
			if (clientId <= 0)
				return BadRequest();

			var data = await _context.Reclamations
				.Where(r => r.ClientId == clientId)
				.Select(r => new ReclamationDto
				{
					ReclamationId = r.ReclamationId,
					ClientId = r.ClientId ?? 0,
					ProductId = r.ProductId,
					Description = r.Description,
					DateCreated = r.DateCreated,
					Status = r.Status
				})
				.ToListAsync();

			return Ok(data);
		}
		// 🔹 POST: api/Client/{clientId}/reclamations
		[HttpPost("{clientId}/reclamations")]
		public async Task<IActionResult> CreateReclamation(
			int clientId,
			CreateReclamationDto dto)
		{
			var rec = new Reclamation
			{
				ClientId = clientId,
				Description = dto.Description,
				Status = "Ouverte" 

			};

			_context.Reclamations.Add(rec);
			await _context.SaveChangesAsync();

			return Ok();
		}
		// GET api/Client/by-user/{userId}
		[HttpGet("by-user/{userId}")]
		public async Task<ActionResult<int>> GetClientIdByUser(int userId)
		{
			if (userId <= 0)
				return BadRequest("Invalid userId");

			var clientId = await _context.Clients
				.Where(c => c.UserId == userId)
				.Select(c => c.ClientId)
				.FirstOrDefaultAsync();

			if (clientId == 0)
				return NotFound();

			return Ok(clientId);
		}

	}

}

