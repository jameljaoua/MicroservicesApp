using AuthAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AuthAPI.Data
{
	public class AuthDbContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
	{
		public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options) { }
	}
}
