using AuthAPI.Contracts;
using AuthAPI.Dtos;
using AuthAPI.Helpers;
using AuthAPI.Models;
using MassTransit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Security.Claims;

namespace AuthAPI.Controllers
{
	//[Authorize]
	[Route("api/[controller]")]
	[ApiController]
	public class AuthController : ControllerBase
	{
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly RoleManager<IdentityRole<int>> _roleManager;
		private readonly IConfiguration _config;
		private readonly IHttpClientFactory _httpClientFactory;
		public AuthController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole<int>> roleManager, IConfiguration config, IHttpClientFactory httpClientFactory)
		{
			_userManager = userManager;
			_roleManager = roleManager;
			_config = config;
			_httpClientFactory = httpClientFactory;
		}


		[HttpPost("register")]
		public async Task<IActionResult> Register(RegisterDto dto)
		{
			var user = new ApplicationUser { UserName = dto.Email, Email = dto.Email, FirstName = dto.FirstName, LastName = dto.LastName };
			var result = await _userManager.CreateAsync(user, dto.Password);
			if (!result.Succeeded) return BadRequest(result.Errors);


			var role = string.IsNullOrWhiteSpace(dto.Role) ? "Client" : dto.Role;
			if (!await _roleManager.RoleExistsAsync(role))
				await _roleManager.CreateAsync(new IdentityRole<int>(role));


			await _userManager.AddToRoleAsync(user, role);
			if (role.Equals("Client", StringComparison.OrdinalIgnoreCase))
			{
				Console.WriteLine(">>> APPEL CLIENTS SERVICE <<<");

				var client = _httpClientFactory.CreateClient("ClientServiceClient");
				var response = await client.PostAsJsonAsync("api/Client", new
				{
					UserId = user.Id,
					user.Email,
					user.FirstName,
					user.LastName
				});

		
			}


			return Ok(new { user.Id, user.Email });
		}


		[HttpPost("login")]
		public async Task<IActionResult> Login(LoginDto dto)
		{
			var user = await _userManager.FindByEmailAsync(dto.Email);
			if (user == null) return Unauthorized();
			if (!await _userManager.CheckPasswordAsync(user, dto.Password)) return Unauthorized();


			var roles = await _userManager.GetRolesAsync(user);
			var token = JwtHelpers.GenerateJwtToken(user, _config, roles);
			return Ok(new { accessToken = token, user = new { user.Id, user.Email, roles } });
		}
		// 1. OBTENIR LE PROFIL (Utilisateur connecté)
		//[Authorize]
		[HttpGet("profile")]
		public async Task<IActionResult> GetProfile()
		{
			// Récupérer l'ID de l'utilisateur à partir du Token JWT
			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
			if (userId == null) return Unauthorized();

			var user = await _userManager.FindByIdAsync(userId);
			if (user == null) return NotFound();

			var role = await _userManager.GetRolesAsync(user);

			return Ok(new
			{
				user.Id,
				user.Email,
				user.FirstName,
				user.LastName,
				Role = role
			});
		}

		// 2. METTRE À JOUR LE PROFIL
		//[Authorize]
		[HttpPut("profile")]
		public async Task<IActionResult> UpdateProfile(UpdateUserDto dto)
		{
			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
			var user = await _userManager.FindByIdAsync(userId!);
			if (user == null) return NotFound();

			user.FirstName = dto.FirstName ?? user.FirstName;
			user.LastName = dto.LastName ?? user.LastName;

			// Si l'email change, il faut aussi changer le UserName
			if (!string.IsNullOrEmpty(dto.Email) && dto.Email != user.Email)
			{
				user.Email = dto.Email;
				user.UserName = dto.Email;
			}

			var result = await _userManager.UpdateAsync(user);
			if (!result.Succeeded) return BadRequest(result.Errors);

			return Ok(new { message = "Profil mis à jour avec succès" });
		}

		// 3. LOGOUT (Côté Serveur)
		[HttpPost("logout")]
		public IActionResult Logout()
		{
			// Avec JWT, le logout se fait principalement côté Client (suppression du token).
			// Mais vous pouvez invalider des cookies si vous en utilisez.
			return Ok(new { message = "Déconnexion réussie. Veuillez supprimer votre token côté client." });
		}

		// 4. SUPPRIMER UN COMPTE (CRUD - Admin ou Soi-même)
		//[Authorize]
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteUser(int id)
		{
			var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
			var currentUserRoles = User.FindAll(ClaimTypes.Role).Select(r => r.Value);

			// Seul un Admin ou l'utilisateur lui-même peut supprimer le compte
			if (currentUserId != id.ToString() && !currentUserRoles.Contains("ResponsableSAV"))
			{
				return Forbid();
			}

			var user = await _userManager.FindByIdAsync(id.ToString());
			if (user == null) return NotFound();

			await _userManager.DeleteAsync(user);
			return Ok(new { message = "Utilisateur supprimé" });
		}
		// 1. AJOUTER UN UTILISATEUR (Action Admin)
		[HttpPost("add-user")]
		// [Authorize(Roles = "Admin")] // Décommentez ceci pour sécuriser l'accès
		public async Task<IActionResult> AddUser(AddUserDto dto)
		{
			var user = new ApplicationUser
			{
				UserName = dto.Email,
				Email = dto.Email,
				FirstName = dto.FirstName,
				LastName = dto.LastName
			};

			var result = await _userManager.CreateAsync(user, dto.Password);
			if (!result.Succeeded) return BadRequest(result.Errors);

			// Attribution du rôle
			var role = string.IsNullOrWhiteSpace(dto.Role) ? "Client" : dto.Role;
			if (!await _roleManager.RoleExistsAsync(role))
				await _roleManager.CreateAsync(new IdentityRole<int>(role));

			await _userManager.AddToRoleAsync(user, role);

			// SYNCHRONISATION : Si c'est un client, on informe ClientAPI
			if (role.Equals("Client", StringComparison.OrdinalIgnoreCase))
			{
				var httpClient = _httpClientFactory.CreateClient("ClientServiceClient");
				await httpClient.PostAsJsonAsync("api/Client", new
				{
					UserId = user.Id,
					user.Email,
					user.FirstName,
					user.LastName
				});
			}

			return Ok(new { Message = "Utilisateur créé avec succès", UserId = user.Id });
		}

		// 2. METTRE À JOUR UN UTILISATEUR
		[HttpPut("{id}")]
		//[Authorize]
		public async Task<IActionResult> UpdateUser(int id, UpdateUserDto dto)
		{
			var user = await _userManager.FindByIdAsync(id.ToString());
			if (user == null) return NotFound();

			// Vérification de sécurité : Seul l'utilisateur ou un Admin peut modifier
			var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
			if (currentUserId != id.ToString() && !User.IsInRole("ResponsableSAV"))
				return Forbid();

			// Mise à jour des champs
			user.FirstName = dto.FirstName ?? user.FirstName;
			user.LastName = dto.LastName ?? user.LastName;

			if (!string.IsNullOrEmpty(dto.Email))
			{
				user.Email = dto.Email;
				user.UserName = dto.Email;
			}

			var result = await _userManager.UpdateAsync(user);
			if (!result.Succeeded) return BadRequest(result.Errors);

			// OPTIONNEL : Envoyer un message MassTransit "UserUpdated" 
			// pour que ClientAPI mette à jour le FullName dans sa base.

			return Ok(new { Message = "Utilisateur mis à jour", User = user });
		}
		// 1. OBTENIR TOUS LES UTILISATEURS (Généralement réservé aux Admins)
		[HttpGet("users")]
		// [Authorize(Roles = "Admin")] 
		public async Task<IActionResult> GetAllUsers()
		{
			var users = await _userManager.Users.ToListAsync();

			// On transforme en DTO pour ne pas renvoyer les mots de passe hachés
			var userList = users.Select(u => new {
				u.Id,
				u.Email,
				u.FirstName,
				u.LastName
			});

			return Ok(userList);
		}

		// 2. OBTENIR UN UTILISATEUR PAR ID
		[HttpGet("users/{id}")]
		//[Authorize]
		public async Task<IActionResult> GetUserById(int id)
		{
			var user = await _userManager.FindByIdAsync(id.ToString());

			if (user == null)
				return NotFound(new { Message = $"Utilisateur avec l'ID {id} non trouvé" });

			// On récupère aussi ses rôles
			var role = await _userManager.GetRolesAsync(user);

			return Ok(new
			{
				user.Id,
				user.Email,
				user.FirstName,
				user.LastName,
				Role = role
			});
		}

	}
}
