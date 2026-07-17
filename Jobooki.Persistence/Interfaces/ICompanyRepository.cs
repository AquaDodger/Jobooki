using Jobooki.Domain.Entities;

namespace Jobooki.Persistence.Interfaces;

public interface ICompanyRepository
{
    public Task<List<Company>> GetAllAsync();

    public Task<Company?> GetByIdAsync(Guid id);

    public Task<Company?> GetByEmployerIdAsync(Guid employerId);

    public Task<bool> ExistsAsync(Guid id);

    public Task AddAsync(Company company);

    public Task UpdateAsync(Company company);

    public Task DeleteAsync(Guid id);

    public Task SaveChangesAsync();
}