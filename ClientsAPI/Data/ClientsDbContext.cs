using ClientsAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace ClientsAPI.Data
{
	public class ClientsDbContext : DbContext
	{
		public ClientsDbContext(DbContextOptions<ClientsDbContext> options) : base(options) { }
		public DbSet<Client> Clients { get; set; }
		public DbSet<Reclamation> Reclamations { get; set; }
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Reclamation>()
				.HasOne(r => r.Client)
				.WithMany(c => c.Reclamations)
				.HasForeignKey(r => r.ClientId);
		}

	}
}
