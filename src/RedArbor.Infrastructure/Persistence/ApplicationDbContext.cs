using Microsoft.EntityFrameworkCore;
using RedArbor.Domain.Entities;
using RedArbor.Infrastructure.Persistence.Configurations;
using System.Data;

namespace RedArbor.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Company> Companies => Set<Company>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new EmployeeConfiguration());
        modelBuilder.ApplyConfiguration(new CompanyConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}
