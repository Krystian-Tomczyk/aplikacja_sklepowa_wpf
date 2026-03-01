using aplikacja_sklepowa.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;

namespace aplikacja_sklepowa.Services
{
    public class ProductService
    {
        private readonly HttpClient _http = new HttpClient();

        private const string BASE_URL = "http://localhost:8080/api/products";

        public async Task<List<Product>> GetAll()
        {
            return await _http.GetFromJsonAsync<List<Product>>(BASE_URL);
        }

        public async Task<Product> GetByBarcode(string barcode)
        {
            return await _http.GetFromJsonAsync<Product>($"{BASE_URL}/scan/{barcode}");
        }

        public async Task AddProduct(Product product)
        {
            var response = await _http.PostAsJsonAsync(BASE_URL, product);
            MessageBox.Show(response.StatusCode.ToString());
        }
    }
}
