using System.Net.Http.Headers;
using System.Net.Http.Json;


namespace SavFrontend.Services;


public class ApiClient
{
	private readonly HttpClient _http = new();


	public void SetToken(string token)
	{
		_http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
	}


	public async Task<T?> GetAsync<T>(string url)
	=> await _http.GetFromJsonAsync<T>(url);


	public async Task<HttpResponseMessage> PostAsync<T>(string url, T data)
	=> await _http.PostAsJsonAsync(url, data);


	public async Task<HttpResponseMessage> PutAsync<T>(string url, T data)
	=> await _http.PutAsJsonAsync(url, data);
}