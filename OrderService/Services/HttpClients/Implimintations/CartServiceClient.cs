//using Microsoft.AspNetCore.Identity.Data;
using OrderService.Data.DTO;
using OrderService.Services.HttpClients.Interfaces;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;

namespace OrderService.Services.HttpClients.Implimintations
{
    public class CartServiceClient : ICartServiceClient
    {
        private readonly IHttpClientFactory _httpClient;

        public CartServiceClient(IHttpClientFactory httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> ClearCartAsync(Guid userId)
        {
            var url = $"https://localhost:44305/api/cart/{userId}";
            var httpClient = _httpClient.CreateClient();
            var token = GetTokenAsync("Customer", "P@ssw0rd").Result;

            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var response = await httpClient.DeleteAsync(url);
            if (response.IsSuccessStatusCode)
            {
                return (true);
            }
            else
            {
                return (false);
            }
        }

        public async Task<string?> GetTokenAsync(string username, string password)
        {
            var loginRequest = new LoginRequest { Username = username, Password = password };
            var formContent = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("Username", username),
                new KeyValuePair<string, string>("Password", password)
            });

            var httpClient = _httpClient.CreateClient();
            var url = "https://localhost:44369/api/auth/login";
            var response =  httpClient.PostAsync(url, formContent).Result;
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStreamAsync();
                var tokenResponse = JsonSerializer.Deserialize<loginResponse>(responseContent);
                return tokenResponse?.token; // Adjust this depending on your API response
            }
            var error = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Login failed: {response.StatusCode} - {error}");
            
            return null;
        }

        public async Task<CartDto?> GetCartAsync(Guid userId, string token)
        {
            var httpClient = _httpClient.CreateClient();
            var url = $"https://localhost:44305/api/cart/get";
            //var token = GetTokenAsync("Customer", "P@ssw0rd").Result;
            if (token.StartsWith("Bearer "))
                token = token.Substring("Bearer ".Length);

            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var response = await httpClient.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                var cart = await response.Content.ReadFromJsonAsync<CartDto>();
                return cart;
            }            
            return null;
        }
    }
    
}
