using SavFrontend.Models;

namespace SavFrontend.Services
{
	public interface IProductService
	{
		Task<IEnumerable<ProductDto>> GetProducts();
		Task<ProductDto> GetProduct(int id);
		Task<HttpResponseMessage> UpdateProduct(ProductDto UpdatedProduct);
		Task<HttpResponseMessage> CreateProduct(ProductDto NewProduct);

		Task DeleteProduct(int id);

	}
}
