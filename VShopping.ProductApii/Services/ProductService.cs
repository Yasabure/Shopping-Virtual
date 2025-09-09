using AutoMapper;
using VShopping.ProductApii.DTOs;
using VShopping.ProductApii.Models;
using VShopping.ProductApii.Repositories;

namespace VShopping.ProductApii.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public ProductService(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task AddProduct(ProductDTO productDto)
        {
            var product = _mapper.Map<Product>(productDto);
            await _productRepository.Add(product);
            productDto.Id = product.Id;
        }

        public async Task DeleteProduct(int id)
        {
            var product = await _productRepository.GetById(id);
            await _productRepository.Delete(product.Id);
        }

        public async Task<ProductDTO> GetById(int id)
        {
            var product = await _productRepository.GetById(id);
            return _mapper.Map<ProductDTO>(product);
        }

        public async  Task<IEnumerable<ProductDTO>> GetProducts()
        {
            var products = await _productRepository.GetAll();
            return _mapper.Map<IEnumerable<ProductDTO>>(products);
        }

        public async Task UpdateProduct(ProductDTO productDto)
        {
            var product = _mapper.Map<Product>(productDto);
            await _productRepository.Update(product);
            
        }
    }
}
