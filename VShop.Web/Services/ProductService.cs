using System.Net.Http;
using System.Text.Json;
using VShop.Web.Models;
using VShop.Web.Services.Contracts;

namespace VShop.Web.Services
{
    public class ProductService : IProductService
    {
        private readonly IHttpClientFactory _clientFactory;
        private const string apiEndpoint     = "api/products";
        private readonly JsonSerializerOptions _options;
        private ProductViewModel productVM;
        private IEnumerable<ProductViewModel> productsVM;
        public ProductService(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }   
     
        public async Task<ProductViewModel> CreateProduct(ProductViewModel product)
        {
            var client = _clientFactory.CreateClient("ProductApi");

            StringContent content = new StringContent(JsonSerializer.Serialize(productVM), System.Text.Encoding.UTF8, "application/json");

            using (var response = client.PostAsync(apiEndpoint, content).Result)
            {
                if (response.IsSuccessStatusCode)
                {
                    var apiResponse = response.Content.ReadAsStreamAsync().Result;
                    productVM = JsonSerializer.DeserializeAsync<ProductViewModel>(apiResponse, _options).Result;
                }
                else
                {
                    return null;    
                }
            }
            return productVM;
        }

        public async Task<bool> DeleteProduct(int id)
        {
            var client = _clientFactory.CreateClient("ProductApi");

            using (var response = client.DeleteAsync(apiEndpoint + id).Result)
            {
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
            }
            return false;

        }

        public async Task<IEnumerable<ProductViewModel>> GetAllProducts()
        {
            var client = _clientFactory.CreateClient("ProductApi");
            using (var response = await client.GetAsync(apiEndpoint))
            {
                if (response.IsSuccessStatusCode)
                {
                    var apiResponse = await response.Content.ReadAsStreamAsync();
                    productsVM = await JsonSerializer.DeserializeAsync<IEnumerable<ProductViewModel>>(apiResponse, _options);
                }
                else
                {
                    return null;    
                }
            }
            return productsVM;
        }

        public async Task<ProductViewModel> GetProductById(int id)
        {
            var client = _clientFactory.CreateClient("ProductApi");

            using (var response = await client.GetAsync(apiEndpoint + id))
            {
                if (response.IsSuccessStatusCode)
                {
                    var apiResponse = await response.Content.ReadAsStreamAsync();
                    productVM = await JsonSerializer.DeserializeAsync<ProductViewModel>(apiResponse, _options);
                }
                else
                {
                    return null;    
                }
            }
            return productVM;
        }

        public async Task<ProductViewModel> UpdateProduct(ProductViewModel product)
        {
           var client = _clientFactory.CreateClient("ProductApi");
           ProductViewModel productVM = new ProductViewModel();

            using (var response = await client.PutAsJsonAsync(apiEndpoint, productVM))
            {
                if (response.IsSuccessStatusCode)
                {
                    var apiResponse = response.Content.ReadAsStreamAsync().Result;
                    productVM = JsonSerializer.DeserializeAsync<ProductViewModel>(apiResponse, _options).Result;
                }
                else
                {
                    return null;
                }
            }
            return productVM;
        }
    }
}
