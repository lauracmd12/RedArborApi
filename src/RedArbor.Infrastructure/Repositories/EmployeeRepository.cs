using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RedArbor.Application.Common;
using RedArbor.Application.Interfaces;
using RedArbor.Domain.Entities;
using RedArbor.Infrastructure.Persistence;

namespace RedArbor.Infrastructure.Repositories;


public class EmployeeRepository : IEmployeeRepository
{
    private readonly ApplicationDbContext _context;
    private readonly string _connectionString;
    public EmployeeRepository(ApplicationDbContext context, string connectionString)
    {
        _context = context;
        _connectionString = connectionString;
    }

    public async Task<IEnumerable<EmployeeResponseDto>> GetAllAsync()
    {
        await using var connection = new SqliteConnection(_connectionString);

        const string sql = """
            SELECT
                e.Id, e.CompanyId,c.name as NameCompany, e.CreatedOn, e.DeletedOn,
                e.Email, e.Fax, e.Name, e.LastLogin, e.Password,
                e.PortalId, e.RoleId, e.StatusId, e.Telephone,
                e.UpdatedOn, e.Username
            FROM Employees E
            INNER JOIN Companies C on c.Id = e.CompanyId
            WHERE e.DeletedOn IS NULL
            ORDER BY e.Id ASC
            """;

        return await connection.QueryAsync<EmployeeResponseDto>(sql);
    }

    public async Task<EmployeeResponseDto?> GetByIdAsync(int id)
    {
        await using var connection = new SqliteConnection(_connectionString);

        const string sql = """
            SELECT
                e.Id, e.CompanyId,c.name as NameCompany, e.CreatedOn, e.DeletedOn,
                e.Email, e.Fax, e.Name, e.LastLogin, e.Password,
                e.PortalId, e.RoleId, e.StatusId, e.Telephone,
                e.UpdatedOn, e.Username
            FROM Employees E
            INNER JOIN Companies C on c.Id = e.CompanyId
            WHERE e.Id = @Id AND DeletedOn IS NULL
            """;

        return await connection.QueryFirstOrDefaultAsync<EmployeeResponseDto>(sql, new { Id = id });
    }

    public async Task<Employee> AddAsync(Employee employee)
    {
        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();
        return employee;
    }

    public async Task UpdateAsync(Employee employee)
    {
        _context.Employees.Update(employee);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee is not null)
        {
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
        }
    }
    public async Task<Employee?> FindByIdAsync(int id)
        => await _context.Employees.FindAsync(id);

    public async Task<bool> ExistsByCompanyIdAsync(int companyId)
    => await _context.Employees.AnyAsync(e => e.CompanyId == companyId && e.DeletedOn == null);
}
