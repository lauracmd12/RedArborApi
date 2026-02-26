using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RedArbor.Application.Interfaces;
using RedArbor.Infrastructure.Persistence;
using RedArbor.Infrastructure.Repositories;

namespace RedArbor.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Lee la ruta del archivo SQLite desde appsettings.json
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=redarbor.db";

        // EF Core con SQLite — para escrituras
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(connectionString));

        // Repositorio — recibe el contexto de EF y la connection string para Dapper
        services.AddScoped<IEmployeeRepository>(provider =>
        {
            var context = provider.GetRequiredService<ApplicationDbContext>();
            return new EmployeeRepository(context, connectionString);
        });

        services.AddScoped<ICompanyRepository>(provider =>
        {
            var context = provider.GetRequiredService<ApplicationDbContext>();
            return new CompanyRepository(context, connectionString);
        });

        return services;
    }
}
