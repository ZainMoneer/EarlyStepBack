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
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
        {
        var categories = await _categoryRepository
            .GetAllAsync(cancellationToken);

        return Ok(categories);
        }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateCategoryRequest request,
        CancellationToken cancellationToken)
        {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest("الاسم مطلوب.");

        var category = await _categoryRepository
            .CreateAsync(request, cancellationToken);

        return Ok(category);
        }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateCategoryRequest request,
        CancellationToken cancellationToken)
        {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest("الاسم مطلوب.");

        var category = await _categoryRepository
            .UpdateAsync(id, request, cancellationToken);

        if (category == null)
            return NotFound("التصنيف غير موجود.");

        return Ok(category);
        }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
        {
        var deleted = await _categoryRepository
            .DeleteAsync(id, cancellationToken);

        if (!deleted)
            return NotFound("التصنيف غير موجود.");

        return Ok("تم حذف التصنيف بنجاح.");
        }
    }
