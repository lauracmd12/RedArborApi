using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using RedArbor.API.Middleware;
using RedArbor.Application.Employees.Commands.CreateEmployee;
using RedArbor.Infrastructure;
using RedArbor.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(CreateEmployeeCommand).Assembly));

builder.Services.AddValidatorsFromAssembly(typeof(CreateEmployeeCommand).Assembly);

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title   = "RedArbor Employee API",
        Version = "v1",
        Description = "API REST para gestion de empleados - Prueba Tecnica RedArbor"
    });
});

var app = builder.Build();

// Crea redarbor.db y la tabla Employees si no existen
InitializeDatabase(app);

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "RedArbor API v1");
    c.RoutePrefix = string.Empty;
});

app.UseMiddleware<ValidationExceptionMiddleware>();
app.UseAuthorization();
app.MapControllers();

app.Run();

// Metodo separado para inicializar la base de datos
static void InitializeDatabase(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.EnsureCreated();
}

public partial class Program { }
