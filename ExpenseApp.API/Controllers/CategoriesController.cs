using ExpenseApp.API.Services.Contract;
using ExpenseApp.API.Utilities.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseApp.API.Controllers;

[Route("api/MyCategory")]
[ApiController]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _service;

    public CategoriesController(ICategoryService service)
    {
        _service = service;
    }


    [HttpPost("AddCategory")]
    public async Task<IActionResult> AddCatogory(AddCategoryDto addCatogory)
    {
        return Ok(await _service.AddCategory(addCatogory));
    }
}
