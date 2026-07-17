using Jobooki.Application.DTOs.Company;

namespace Jobooki.Application.Interfaces;

public interface ICompanyService
{
    Task<CompanyDto> GetCompanyAsync(Guid employerId);
    Task UpdateCompanyAsync(Guid employerId, UpdateCompanyDto dto);
}