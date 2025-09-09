using AutoMapper;
using VShopping.ProductApii.DTOs;
using VShopping.ProductApii.Models;
using VShopping.ProductApii.Repositories;

namespace VShopping.ProductApii.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _CategoryRepository;
        private readonly IMapper _mapper;

        public CategoryService(ICategoryRepository categoryRepository, IMapper mapper)
        {
            _CategoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public async Task AddCategory(CategoryDTO categoryDto)
        {
            var category = _mapper.Map<Category>(categoryDto);
            await _CategoryRepository.Add(category);
            categoryDto.CategoryId = category.CategoryId;
        }

        public async Task DeleteCategory(int id)
        {
            var category = _CategoryRepository.GetById(id).Result;
            await _CategoryRepository.Delete(category.CategoryId);
        }

        public async Task<CategoryDTO> GetById(int id)
        {
            var category = await _CategoryRepository.GetById(id);
            return _mapper.Map<CategoryDTO>(category);
        }

        public async Task<IEnumerable<CategoryDTO>> GetCategories()
        {
            var categories = await _CategoryRepository.GetAll();
            return _mapper.Map<IEnumerable<CategoryDTO>>(categories);
        }

        public async Task<IEnumerable<CategoryDTO>> GetProductsByCategoryId()
        {
            var categories = await _CategoryRepository.GetAll();
            return _mapper.Map<IEnumerable<CategoryDTO>>(categories);
        }

        public async Task UpdateCategory(CategoryDTO categoryDto)
        {
            var category = _mapper.Map<Category>(categoryDto);
            await _CategoryRepository.Update(category);
        }
    }
}
