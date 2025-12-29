using InterventionsAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace InterventionsAPI.Data
{
	public class InterventionsDbContext : DbContext
	{
		public InterventionsDbContext(DbContextOptions<InterventionsDbContext> options) : base(options) { }
		public DbSet<Intervention> Interventions { get; set; }
	}
}
