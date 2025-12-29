using InterventionsAPI.Consumer;
using InterventionsAPI.Data;
using MassTransit;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<InterventionsDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("InterventionsDbContext") ?? throw new InvalidOperationException("Connection string 'OrdersAPIContext' not found.")));
builder.Services.AddHttpClient();
// Program.cs de InterventionsAPI
builder.Services.AddHttpClient("OrdersApi", client => {
	client.BaseAddress = new Uri("https://localhost:44386/"); // Port de OrdersAPI
});

builder.Services.AddHttpClient("ProductsApi", client => {
	client.BaseAddress = new Uri("https://localhost:44375/"); // Port de ProductsAPI
});
builder.Services.AddMassTransit(x =>
{
	x.AddConsumer<ReclamationCreatedConsumer>();
	x.UsingRabbitMq((context, cfg) =>
	{
		cfg.Host("localhost", "/", h =>
		{
			h.Username("guest");
			h.Password("guest");
		});
		cfg.ReceiveEndpoint("event-listener", e =>
		{
			e.ConfigureConsumer<ReclamationCreatedConsumer>(context);
		});
	});
});

builder.Services.AddControllers();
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
