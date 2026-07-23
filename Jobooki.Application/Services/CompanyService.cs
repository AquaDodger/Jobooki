using Jobooki.Application.DTOs.Company;
using Jobooki.Application.Interfaces;
using Jobooki.Persistence.Interfaces;

namespace Jobooki.Application.Services;

public class CompanyService : ICompanyService
{
    private readonly ICompanyRepository _companyRepository;

    public CompanyService(ICompanyRepository companyRepository)
    {
        _companyRepository = companyRepository;
    }

    public async Task<CompanyDto> GetCompanyProfileAsync(Guid employerId)
    {
        var company = await _companyRepository.GetByEmployerIdAsync(employerId);

        if (company is null)
            throw new Exception("Company not found.");

        return new CompanyDto(
            company.Id,
            company.Name,
            company.Description,
            company.Website,
            company.Email,
            company.PhoneNumber,
            company.LogoPath);
    }

    public async Task UpdateCompanyAsync(Guid employerId, UpdateCompanyDto dto)
    {
        var company = await _companyRepository.GetByEmployerIdAsync(employerId);

        if (company is null)
            throw new Exception("Company not found.");

        company.Name = dto.Name;
        company.Description = dto.Description;
        company.Website = dto.Website;
        company.Email = dto.Email;
        company.PhoneNumber = dto.PhoneNumber;
        company.LogoPath = dto.LogoPath;
        company.ModifiedAt = DateTime.UtcNow;

        await _companyRepository.UpdateAsync(company);
        await _companyRepository.SaveChangesAsync();
    }
}