using ClientsAPI.Consumer;
using ClientsAPI.Data;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SavFrontend.Models.Profiles;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<ClientsDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("ClientsDbContext") ?? throw new InvalidOperationException("Connection string 'ClientsDbContext' not found.")));

// Add services to the container.
builder.Services.AddMassTransit(options =>
{
	options.AddConsumer<UserCreatedConsumer>();
	options.UsingRabbitMq((context, cfg) =>
	{
		cfg.Host("localhost", "/", h =>
		{
			h.Username("guest");
			h.Password("guest");
		});
		cfg.ConfigureEndpoints(context); 
	});
});

builder.Services.AddControllers();
builder.Services.AddAutoMapper(typeof(ClientProfile));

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

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("BlazorPolicy");

app.UseAuthorization();

app.MapControllers();

app.Run();
