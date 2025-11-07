using Microsoft.AspNetCore.Mvc;
using VShopping.ProductApii.DTOs;
using VShopping.ProductApii.Services;

namespace VShopping.ProductApii.Controllers
{
    [Route("Api/[Controller]")]
    [ApiController]
    public class CategoriesController : Controller
    {
        private readonly ICategoryService _Cservice;

        public CategoriesController(ICategoryService cservice)
        {
            _Cservice = cservice;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDTO>>> GetCategories()
        {
            var categoriesDto = await _Cservice.GetCategories();
            if (categoriesDto == null)
            {
                return NotFound();
            }
            return Ok(categoriesDto);
        }
        [HttpGet("Products")]
        public async Task<ActionResult<IEnumerable<CategoryDTO>>> GetCategoriesProducts()
        {
            var categoriesDto = await _Cservice.GetProductsByCategoryId();
            if (categoriesDto == null)
            {
                return NotFound();
            }
            return Ok(categoriesDto);
        }
        [HttpGet("{id:int}", Name = "GetCategory")]
        public async Task<ActionResult<IEnumerable<CategoryDTO>>> GetCategorieById(int id)
        {
            var categorieDto = await _Cservice.GetById(id);
            if (categorieDto == null)
            {
                return NotFound();
            }
            return Ok(categorieDto);
        }
        [HttpPost]
        public async Task<ActionResult> CreateCategory([FromBody] CategoryDTO categoryDto)
        {
            if (categoryDto == null)
            {
                return BadRequest("Invalid Data");
            }
            await _Cservice.AddCategory(categoryDto);
            return new CreatedAtRouteResult("GetCategory",
                new { id = categoryDto.CategoryId }, categoryDto);
        }
        [HttpPut]
        public async Task<ActionResult> UpdateCategory([FromBody] CategoryDTO categoryDto)
        {
            if (categoryDto == null)
            {
                return BadRequest("Invalid Data");
            }
            await _Cservice.UpdateCategory(categoryDto);
            return Ok(categoryDto);
        }

        [HttpDelete]
        public async Task<ActionResult> DeleteCategory(int id)
        {
            var categoryDto = await _Cservice.GetById(id);
            if (categoryDto == null)
            {
                return NotFound();
            }
            await _Cservice.DeleteCategory(id);
            return Ok(categoryDto);


        }
    }
}
// End of the file CategoriesController.cs
