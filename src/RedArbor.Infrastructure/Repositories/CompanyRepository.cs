using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RedArbor.Application.Common;
using RedArbor.Application.Interfaces;
using RedArbor.Domain.Entities;
using RedArbor.Infrastructure.Persistence;

namespace RedArbor.Infrastructure.Repositories;


public class CompanyRepository : ICompanyRepository
{
    private readonly ApplicationDbContext _context;
    private readonly string _connectionString;

    public CompanyRepository(ApplicationDbContext context, string connectionString)
    {
        _context = context;
        _connectionString = connectionString;
    }

    public async Task<IEnumerable<CompanyDto>> GetAllAsync()
    {
        await using var connection = new SqliteConnection(_connectionString);

        const string sql = """SELECT Id, name FROM Companies ORDER BY Id ASC """;

        return await connection.QueryAsync<CompanyDto>(sql);
    }

    public async Task<CompanyDto?> GetByIdAsync(int id)
    {
        await using var connection = new SqliteConnection(_connectionString);

        const string sql = """SELECT Id, name FROM Companies WHERE Id = @Id""";

        return await connection.QueryFirstOrDefaultAsync<CompanyDto>(sql, new { Id = id });
    }
    public async Task<bool> ExistsAsync(int companyId)
    {
        await using var connection = new SqliteConnection(_connectionString);
        const string sql = "SELECT COUNT(1) FROM Companies WHERE Id = @Id";
        var count = await connection.ExecuteScalarAsync<int>(sql, new { Id = companyId });
        return count > 0;
    }
    public async Task<bool> ExistsByNameAsync(string name)
    => await _context.Companies.AnyAsync(c => c.Name.ToLower() == name.ToLower().Trim());

    public async Task<Company> AddAsync(Company company)
    {
        _context.Companies.Add(company);
        await _context.SaveChangesAsync();
        return company;
    }

    public async Task<Company?> FindByIdAsync(int id)
        => await _context.Companies.FindAsync(id);

    public async Task UpdateAsync(Company companies)
    {
        _context.Companies.Update(companies);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var Companies = await _context.Companies.FindAsync(id);
        if (Companies is not null)
        {
            _context.Companies.Remove(Companies);
            await _context.SaveChangesAsync();
        }
    }
}
