using EarlyStep.BLL.Interfaces;
using EarlyStep.Contracts.DTOS.Requests.CategoryRequests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EarlySteap.PL.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,SuperAdmin")]
public class CategoriesController : ControllerBase
    {
    private readonly ICategoryRepository _categoryRepository;

    public CategoriesController(ICategoryRepository categoryRepository)
        {
        _categoryRepository = categoryRepository;
        }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
        var categories = await _categoryRepository.GetAllAsync(cancellationToken);
        return Ok(categories);
        }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCategoryRequest request, CancellationToken cancellationToken)
        {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest("الاسم مطلوب.");

        var category = await _categoryRepository.CreateAsync(request, cancellationToken);
        return Ok(category);
        }
    }
