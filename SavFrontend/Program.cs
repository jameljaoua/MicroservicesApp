using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using SavFrontend;
using SavFrontend.Services;
using SavFrontend;
using Microsoft.AspNetCore.Components.Web;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");

/* ================= AUTH API ================= */
builder.Services.AddHttpClient("AuthAPI", client =>
{
	client.BaseAddress = new Uri("https://localhost:7222/");
});

/* ================= PRODUCT API ================= */
builder.Services.AddHttpClient("ProductAPI", client =>
{
	client.BaseAddress = new Uri("https://localhost:44375/");
});
/* ================= CLIENT API ================= */

builder.Services.AddHttpClient("ClientAPI", client =>
{
	client.BaseAddress = new Uri("https://localhost:7020/");
});

/* ================= SERVICES ================= */
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IReclamationService, ReclamationService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<ApiClient>();

await builder.Build().RunAsync();
