using ExpenseApp.API.Data;
using ExpenseApp.API.Models;
using ExpenseApp.API.Services.Contract;
using ExpenseApp.API.Utilities.Dto;

namespace ExpenseApp.API.Services;

public class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext _context;

    public CategoryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<string> AddCategory(AddCategoryDto categoryDto)
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = categoryDto.Name,
            CategoryType = categoryDto.CategoryType,
            CreatedOn = DateTime.Now,
        };
        await _context.Categories.AddAsync(category);
        var result = await _context.SaveChangesAsync();
        if(result <= 0)
        {
            return "Failed to add category.";
        }
        return category.Id.ToString();
    }

    public Task<bool> DeleteCategory(Guid categoryId)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<GetCategoryDto>> GetAllCategories()
    {
        throw new NotImplementedException();
    }

    public Task<bool> UpdateCategory(Guid categoryId, UpdateCategoryDto category)
    {
        throw new NotImplementedException();
    }
}
