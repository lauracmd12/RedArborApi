using RedArbor.Application.Common;
using RedArbor.Domain.Entities;

namespace RedArbor.Application.Interfaces;

public interface IEmployeeRepository
{
    // ── LECTURAS (Dapper) ──────────────────────────────
    Task<IEnumerable<EmployeeResponseDto>> GetAllAsync();
    Task<EmployeeResponseDto?> GetByIdAsync(int id);

    // ── ESCRITURAS (Entity Framework) ──────────────────
    Task<Employee> AddAsync(Employee employee);
    Task UpdateAsync(Employee employee);
    Task DeleteAsync(int id);
    Task<Employee?> FindByIdAsync(int id);
    Task<bool> ExistsByCompanyIdAsync(int companyId);
}
