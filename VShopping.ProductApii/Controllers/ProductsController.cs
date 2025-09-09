using Microsoft.AspNetCore.Mvc;
using VShopping.ProductApii.DTOs;
using VShopping.ProductApii.Services;

namespace VShopping.ProductApii.Context
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : Controller
    {
        private readonly IProductService _pService;

        public ProductsController(IProductService pService)
        {
            _pService = pService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> GetProducts()
        {
            var productsDto = await _pService.GetProducts();
            if (productsDto == null)
            {
                return NotFound();
            }
            return Ok(productsDto);
        }
        [HttpGet("{id:int}", Name = "GetProduct")]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> GetProductById(int id)
        {
            var productDto = await _pService.GetById(id);
            if (productDto == null)
            {
                return NotFound();
            }
            return Ok(productDto);
        }
        [HttpPost]
        public async Task<ActionResult> CreateProduct([FromBody] ProductDTO productDto)
        {
            if (productDto == null)
            {
                return BadRequest("Invalid Data");
            }
            await _pService.AddProduct(productDto);
            return new CreatedAtRouteResult("GetProduct",
                new { id = productDto.Id }, productDto);
        }
        [HttpPut]
        public async Task<ActionResult> UpdateProduct([FromBody] ProductDTO productDto)
        {
            if (productDto == null)
            {
                return BadRequest("Invalid Data");
            }
            await _pService.UpdateProduct(productDto);
            return Ok(productDto);
        }
        [HttpDelete]
        public async Task<ActionResult> DeleteProduct(int id)
        {
            await _pService.DeleteProduct(id);
            return Ok();
        }

    }
}
