using EarlyStep.BLL.Interfaces;
using EarlyStep.Contracts.DTOS.Requests.CategoryRequests;
using EarlyStep.Contracts.DTOS.Responses.CategoryResponses;
using EarlyStep.DAL.Data;
using EarlyStep.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace EarlyStep.BLL.Repository;

public class CategoryRepository : ICategoryRepository
    {
    private readonly ApplicationDbContext _context;

    public CategoryRepository(ApplicationDbContext context)
        {
        _context = context;
        }

    public async Task<List<CategoryResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
        {
        return await _context.Categories
            .Where(c => !c.IsDeleted)
            .OrderBy(c => c.Name)
            .Select(c => new CategoryResponse
                {
                Id = c.Id,
                Name = c.Name,
                IsDeleted = c.IsDeleted,
                IsInInitialAssessment = c.IsInInitialAssessment,
                })
            .ToListAsync(cancellationToken);
        }
    public async Task<CategoryResponse> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default)
        {
        var category = new Category
            {
            Id = Guid.NewGuid(),
            Name = request.Name
            };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync(cancellationToken);

        return new CategoryResponse
            {
            Id = category.Id,
            Name = category.Name
            };
        }


    public async Task<CategoryResponse?> UpdateAsync(
    Guid id,
    UpdateCategoryRequest request,
    CancellationToken cancellationToken = default)
        {
        var category = await _context.Categories
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (category == null)
            return null;

        category.Name = request.Name;

        await _context.SaveChangesAsync(cancellationToken);

        return new CategoryResponse
            {
            Id = category.Id,
            Name = category.Name,
         

            };
        }

    public async Task<bool> DeleteAsync(
      Guid id,
      CancellationToken cancellationToken = default)
        {
        var category = await _context.Categories
            .Include(c => c.Activities)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (category == null)
            return false;

        category.IsDeleted = true;

        foreach (var activity in category.Activities)
            {
            activity.IsDeleted = true;
            }

        await _context.SaveChangesAsync(cancellationToken);

        return true;
        }
    }
