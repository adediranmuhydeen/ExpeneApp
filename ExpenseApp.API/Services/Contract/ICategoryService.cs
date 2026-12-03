using ExpenseApp.API.Utilities.Dto;

namespace ExpenseApp.API.Services.Contract;

public interface ICategoryService
{
    Task<string> AddCategory(AddCategoryDto category);
    Task<IEnumerable<GetCategoryDto>> GetAllCategories();
    Task<bool> UpdateCategory(Guid categoryId, UpdateCategoryDto category);
    Task<bool> DeleteCategory(Guid categoryId);
}
