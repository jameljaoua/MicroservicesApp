using SavFrontend.Models;
using System.Net.Http.Json;

namespace SavFrontend.Services
{
	public class ProductService : IProductService
	{
		private readonly HttpClient _http;

		public ProductService(IHttpClientFactory factory)
		{
			_http = factory.CreateClient("ProductAPI");
		}

		public async Task<IEnumerable<ProductDto>> GetProducts()
		{
			return await _http.GetFromJsonAsync<IEnumerable<ProductDto>>(
				"api/Products"
			) ?? Enumerable.Empty<ProductDto>();
		}
		public async Task<ProductDto> GetProduct(int id)

		{

			return await _http.GetFromJsonAsync<ProductDto>($"api/Products/{id}");

		}

		public async Task<HttpResponseMessage> UpdateProduct(ProductDto UpdatedProduct)
		{
			return await _http.PutAsJsonAsync<ProductDto>($"api/Products/{UpdatedProduct.ProductId}", UpdatedProduct);
		}
		public async Task DeleteProduct(int id)
		{
			await _http.DeleteAsync($"api/Products/{id}");
		}
		public async Task<HttpResponseMessage> CreateProduct(ProductDto NewProduct)
		{
			return await _http.PostAsJsonAsync<ProductDto>($"api/Products", NewProduct);
		}
	}
}
