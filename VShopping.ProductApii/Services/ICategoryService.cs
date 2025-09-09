using VShopping.ProductApii.DTOs;

namespace VShopping.ProductApii.Services
{
    public interface ICategoryService
    {
        Task <IEnumerable<CategoryDTO>> GetCategories();
        Task<IEnumerable<CategoryDTO>> GetProductsByCategoryId();
        Task <CategoryDTO> GetById(int id);
        Task  AddCategory(CategoryDTO categoryDto);
        Task  UpdateCategory(CategoryDTO categoryDto);
        Task  DeleteCategory(int id);

    }
}
