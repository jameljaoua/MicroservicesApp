using InterventionsAPI.Data;
using InterventionsAPI.Dtos;
using InterventionsAPI.Events;
using InterventionsAPI.Models;
using MassTransit;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InterventionsAPI.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class InterventionsController : ControllerBase
	{
		private readonly InterventionsDbContext _db;
		private readonly IHttpClientFactory _httpFactory;
		private readonly IPublishEndpoint _publisher;


		public InterventionsController(InterventionsDbContext db, IHttpClientFactory httpFactory, IPublishEndpoint publisher)
		{
			_db = db;
			_httpFactory = httpFactory;
			_publisher = publisher;
		}


		[HttpGet]
		public async Task<IActionResult> GetAll()
		{
			var list = await _db.Interventions.ToListAsync();
			return Ok(list.Select(i => new InterventionDto
			{
				InterventionId = i.InterventionId,
				ReclamationId = i.ReclamationId,
				ClientId = i.ClientId,
				ProductId = i.ProductId,
				ScheduledAt = i.ScheduledAt,
				TotalAmount = i.TotalAmount,
				Status = i.Status
			}));
		}


		[HttpPut("{id}/complete")]
		public async Task<IActionResult> Complete(int id, CompleteInterventionDto dto)
		{
			// 1. Rechercher l'intervention dans la base locale
			var itv = await _db.Interventions.FindAsync(id);
			if (itv == null) return NotFound(new { message = "Intervention non trouvée" });

			try
			{
				// 2. Récupérer la LISTE des commandes pour ce produit depuis OrdersAPI
				var ordersClient = _httpFactory.CreateClient("OrdersApi");
				var orders = await ordersClient.GetFromJsonAsync<List<OrderDto>>($"api/Orders/product/{itv.ProductId}");

				if (orders == null || !orders.Any())
				{
					return BadRequest(new { message = "Aucune commande trouvée pour ce produit. Impossible de vérifier la garantie." });
				}

				// On prend la commande la plus récente (pour avoir la garantie la plus longue)
				var lastOrder = orders.OrderByDescending(o => o.OrderDate).First();

				// 3. Appeler ProductsAPI pour calculer le statut de la garantie
				var productsClient = _httpFactory.CreateClient("ProductsApi");

				// On passe la date d'achat en paramètre d'URL (Query String)
				string purchaseDateStr = lastOrder.OrderDate.ToString("yyyy-MM-dd");
				var warrantyUrl = $"api/Products/{itv.ProductId}/warranty-status?purchaseDate={purchaseDateStr}";

				var warranty = await productsClient.GetFromJsonAsync<WarrantyStatusDto>(warrantyUrl);

				if (warranty == null)
				{
					return StatusCode(500, "Impossible de calculer le statut de la garantie via l'API Products.");
				}

				// 4. Appliquer la logique métier et mettre à jour l'intervention
				itv.IsUnderWarranty = warranty.IsUnderWarranty;
				itv.PartsCost = dto.PartsCost;
				itv.LaborHours = dto.LaborHours;
				itv.LaborRate = dto.LaborRate;

				// Si c'est sous garantie, le montant total est 0, sinon on calcule
				itv.TotalAmount = itv.IsUnderWarranty
					? 0m
					: (decimal)(dto.PartsCost + (dto.LaborHours * dto.LaborRate));

				itv.Status = "Done";

				// 5. Sauvegarder dans la base de données Interventions
				await _db.SaveChangesAsync();

				// 6. Publier l'événement vers RabbitMQ via MassTransit
				await _publisher.Publish(new InterventionCompletedEvent(itv.InterventionId, itv.TotalAmount));

				return Ok(new
				{
					Message = "Intervention complétée avec succès",
					Data = itv,
					WarrantyDetails = warranty
				});
			}
			catch (HttpRequestException ex)
			{
				return StatusCode(503, new { message = "Erreur de communication avec les services externes", error = ex.Message });
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = "Une erreur interne est survenue", error = ex.Message });
			}
		}
		// PUT: api/Intervention/5
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[HttpPut("{id}")]
		public async Task<IActionResult> PutIntervention(int id, Intervention intervention)
		{
			if (id != intervention.InterventionId)
			{
				return BadRequest();
			}

			_db.Entry(intervention).State = EntityState.Modified;

			try
			{
				await _db.SaveChangesAsync();
			}
			catch (DbUpdateConcurrencyException)
			{
				if (!InterventionExists(id))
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

		// POST: api/Intervention
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[HttpPost]
		public async Task<ActionResult<Intervention>> PostInterventions(Intervention intervention)
		{
			_db.Interventions.Add(intervention);
			await _db.SaveChangesAsync();

			return CreatedAtAction("GetAll", new { id = intervention.InterventionId }, intervention);
		}

		// DELETE: api/Intervention/5
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteIntervention(int id)
		{
			var intervention = await _db.Interventions.FindAsync(id);
			if (intervention == null)
			{
				return NotFound();
			}

			_db.Interventions.Remove(intervention);
			await _db.SaveChangesAsync();

			return NoContent();
		}
		private bool InterventionExists(int id)
		{
			return _db.Interventions.Any(e => e.InterventionId == id);
		}
	}
}