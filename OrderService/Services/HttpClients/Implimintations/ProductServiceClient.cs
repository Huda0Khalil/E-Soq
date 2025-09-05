using OrderService.Data.DTO;
using OrderService.Services.HttpClients.Interfaces;
using System.Net.Http.Headers;
using System.Text.Json;

namespace OrderService.Services.HttpClients.Implimintations
{
    public class ProductServiceClient : IProductServiceClient
    {
        private readonly IHttpClientFactory _httpClient;
        public ProductServiceClient(IHttpClientFactory httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<ProductDto?> GetProductByIdAsync(Guid productId)
        {
            var url = $"https://localhost:7132/api/Products/{productId}";
            var token =  GetTokenAsync("Customer","P@ssw0rd").Result;
            var httpClient = _httpClient.CreateClient();

            //httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var response = await httpClient.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                var product = await response.Content.ReadFromJsonAsync<ProductDto>();
                return product;
            }
            return null;
        }

        public async Task<bool> UpdateProductStockAsync(List<UpdateProductStockDto> updateProductStocks,bool isRestore)
        {
            var url = $"https://localhost:7132/api/Products/stocks?isRestore={isRestore.ToString().ToLower()}";
            var httpClient = _httpClient.CreateClient();
            var token = GetTokenAsync("Customer", "P@ssw0rd").Result;
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Serialize the updateProductStocks list to JSON
            var jsonContent = new StringContent(JsonSerializer.Serialize(updateProductStocks), System.Text.Encoding.UTF8, "application/json");

            var response = await httpClient.PutAsync(url, jsonContent);
            if ( response.IsSuccessStatusCode == false)
            {
                throw new Exception("Failed to update stock");
            }
            return response.IsSuccessStatusCode;
        }

        private async Task<string?> GetTokenAsync(string username, string password)
        {
            var loginRequest = new LoginRequest { Username = username, Password = password };
            var formContent = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("Username", username),
                new KeyValuePair<string, string>("Password", password)
            });

            var httpClient = _httpClient.CreateClient();
            //httpClient.BaseAddress = new Uri("https://localhost:44369/");
            var url = "https://localhost:44369/api/auth/login";
            //var request = new HttpRequestMessage(HttpMethod.Post, url);
            var r = httpClient.PostAsync(url, formContent).Result;
            if (r.IsSuccessStatusCode)
            {
                var responseContent = await r.Content.ReadAsStreamAsync();
                var tokenResponse = JsonSerializer.Deserialize<loginResponse>(responseContent);
                return tokenResponse?.token; // Adjust this depending on your API response
            }
            var error = await r.Content.ReadAsStringAsync();
            Console.WriteLine($"Login failed: {r.StatusCode} - {error}");
            return null;
        }
        }
    }
