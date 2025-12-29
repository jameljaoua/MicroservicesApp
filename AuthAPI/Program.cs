using AuthAPI.Data;
using AuthAPI.Models;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SavFrontend.Models.Profiles;
using SavFrontend.Services;
using System.Text;


var builder = WebApplication.CreateBuilder(args);


// Configuration
builder.Configuration.AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true);
builder.Services.AddHttpClient("ClientServiceClient", client =>
{
    client.BaseAddress = new Uri("https://localhost:7020/");
})

.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    // Ignore les erreurs SSL en local
    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
});
builder.Services.AddHttpClient<IUserService, UserService>(client =>
{
	client.BaseAddress = new Uri("https://localhost:7009/");
});
// DbContext - SQLite pour dev
builder.Services.AddDbContext<AuthDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
// Identity
builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
	options.Password.RequireNonAlphanumeric = false;
	options.Password.RequireUppercase = false;
})
.AddRoles<IdentityRole<int>>()
.AddEntityFrameworkStores<AuthDbContext>()
.AddSignInManager();
builder.Services.AddMassTransit(x => {
	x.UsingRabbitMq((context, cfg) => {
		cfg.Host("localhost", "/", h => {
			h.Username("guest");
			h.Password("guest");
		});
	});
});

// JWT
var jwtKey = builder.Configuration["Jwt:Key"] ?? "CHANGE_THIS_KEY_FOR_PROD_very_long_secret";
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));


builder.Services.AddAuthentication(options =>
{
	options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
	options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
	options.TokenValidationParameters = new TokenValidationParameters
	{
		ValidateIssuer = false,
		ValidateAudience = false,
		ValidateIssuerSigningKey = true,
		IssuerSigningKey = signingKey,
		ClockSkew = TimeSpan.Zero
	};
});


builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddAutoMapper(typeof(UserProfile));

builder.Services.AddCors(options =>
{
	options.AddPolicy("BlazorPolicy", policy =>
	{
		policy
			.WithOrigins("https://localhost:7009") // URL de Blazor
			.AllowAnyHeader()
			.AllowAnyMethod();
	});
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
	c.AddSecurityDefinition("Bearer", new()
	{
		Name = "Authorization",
		Type = SecuritySchemeType.ApiKey,
		Scheme = "Bearer",
		BearerFormat = "JWT",
		In = ParameterLocation.Header,
		Description = "Enter: Bearer {your JWT token}"
	});

	c.AddSecurityRequirement(new()
	{
		{
			new OpenApiSecurityScheme
			{
				Reference = new OpenApiReference
				{
					Type = ReferenceType.SecurityScheme,
					Id = "Bearer"
				}
			},
			Array.Empty<string>()
		}
	});
});


var app = builder.Build();


if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}


app.UseRouting();
app.UseCors("BlazorPolicy");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();


app.Run();