using VShopping.ProductApii.DTOs;

namespace VShopping.ProductApii.Services
{
    public interface IProductService
    {
        Task <IEnumerable<ProductDTO>> GetProducts();
        Task <ProductDTO> GetById(int id);
        Task  AddProduct(ProductDTO productDto);
        Task  UpdateProduct(ProductDTO productDto);
        Task  DeleteProduct(int id);
    }
}
