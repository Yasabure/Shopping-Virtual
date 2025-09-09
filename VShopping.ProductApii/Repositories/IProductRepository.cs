using VShopping.ProductApii.Models;

namespace VShopping.ProductApii.Repositories
{
    public interface IProductRepository
    {
        public Task<IEnumerable<Product>> GetAll();
        public Task<Product> GetById(int id);
        public Task<Product> Add(Product product);
        public Task<Product> Update(Product product);
        public Task<Product> Delete(int id);
    }
}
