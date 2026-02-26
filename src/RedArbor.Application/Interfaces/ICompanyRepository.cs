using RedArbor.Application.Common;
using RedArbor.Domain.Entities;

namespace RedArbor.Application.Interfaces;

public interface ICompanyRepository
{
    Task<bool> ExistsAsync(int companyId);
    Task<bool> ExistsByNameAsync(string name);

    Task<Company> AddAsync(Company company);

    Task<IEnumerable<CompanyDto>> GetAllAsync();

    Task<CompanyDto?> GetByIdAsync(int id);

    Task<Company?> FindByIdAsync(int id);

    Task UpdateAsync(Company companie);

    Task DeleteAsync(int id);
}
