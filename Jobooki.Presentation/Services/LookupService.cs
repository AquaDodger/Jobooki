using Jobooki.Domain.Entities;
using Jobooki.Persistence.Context;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Jobooki.Presentation.Services;

public class LookupService
{
    private readonly JobookiDbContext _context;

    public LookupService(JobookiDbContext context)
    {
        _context = context;
    }

    public async Task<List<SelectListItem>> GetProvincesAsync(Guid? selected = null)
    {
        return await _context.Provinces
            .OrderBy(x => x.Name)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name,
                Selected = selected == x.Id
            })
            .ToListAsync();
    }

    public async Task<List<SelectListItem>> GetCitiesAsync(Guid provinceId, Guid? selected = null)
    {
        return await _context.Cities
            .Where(x => x.ProvinceId == provinceId)
            .OrderBy(x => x.Name)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name,
                Selected = selected == x.Id
            })
            .ToListAsync();
    }

    public async Task<List<SelectListItem>> GetCitiesAsync()
    {
        return await _context.Cities
            .OrderBy(x => x.Name)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name
            })
            .ToListAsync();
    }

    public async Task<int> GetCompaniesCountAsync()
    {
        return await _context.Companies.CountAsync(x => !x.IsDeleted);
    }

    public async Task<List<SelectListItem>> GetCategoriesAsync(Guid? selected = null)
    {
        return await _context.Categories
            .OrderBy(x => x.Name)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name,
                Selected = selected == x.Id
            })
            .ToListAsync();
    }

    public async Task<List<SelectListItem>> GetCompanyBranchesAsync(Guid companyId, Guid? selected = null)
    {
        return await _context.CompanyBranches
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .Include(x => x.City)
            .OrderBy(x => x.Name)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name + " - " + x.City.Name,
                Selected = selected == x.Id
            })
            .ToListAsync();
    }

    public async Task<Guid?> GetUserCompanyIdAsync(Guid userId)
    {
        return await _context.Users
            .Where(x => x.Id == userId)
            .Select(x => x.CompanyId)
            .FirstOrDefaultAsync();
    }
}
