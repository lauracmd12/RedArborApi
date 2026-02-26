using FluentAssertions;
using Moq;
using RedArbor.Application.Common;
using RedArbor.Application.Employees.Commands.CreateEmployee;
using RedArbor.Application.Employees.Commands.DeleteEmployee;
using RedArbor.Application.Employees.Commands.PatchEmployee;
using RedArbor.Application.Employees.Commands.UpdateEmployee;
using RedArbor.Application.Employees.Queries.GetAlls;
using RedArbor.Application.Employees.Queries.GetById;
using RedArbor.Application.Companies.Commands.CreateCompany;
using RedArbor.Application.Companies.Commands.DeleteCompany;
using RedArbor.Application.Companies.Commands.UpdateCompany;
using RedArbor.Application.Interfaces;
using RedArbor.Domain.Entities;
using Xunit;

namespace RedArbor.UnitTests.Handlers;

public class HandlerTests
{
    private readonly Mock<IEmployeeRepository> _employeeRepoMock = new();
    private readonly Mock<ICompanyRepository>  _companyRepoMock  = new();

    private static DateTime FechaValida => new DateTime(2024, 1, 1);

    // ════════════════════════════════════════════════
    // EMPLOYEE — CREATE
    // ════════════════════════════════════════════════

    [Fact]
    public async Task CreateEmployee_CompaniaNoExiste_RetornaFail()
    {
        _companyRepoMock.Setup(r => r.ExistsAsync(1)).ReturnsAsync(false);

        var handler = new CreateEmployeeCommandHandler(
            _employeeRepoMock.Object,
            _companyRepoMock.Object);

        var result = await handler.Handle(BuildCreateEmployeeCommand(), CancellationToken.None);

        result.Success.Should().BeFalse();
        result.ErrorField.Should().Be("CompanyId");
        _employeeRepoMock.Verify(r => r.AddAsync(It.IsAny<Employee>()), Times.Never);
    }

    [Fact]
    public async Task CreateEmployee_DatosValidos_RetornaOk()
    {
        _companyRepoMock.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);

        var empleado = Employee.Create(1, "test1@test.com", "test", 1, 1, 1, "test1");
        _employeeRepoMock.Setup(r => r.AddAsync(It.IsAny<Employee>())).ReturnsAsync(empleado);

        var handler = new CreateEmployeeCommandHandler(
            _employeeRepoMock.Object,
            _companyRepoMock.Object);

        var result = await handler.Handle(BuildCreateEmployeeCommand(), CancellationToken.None);

        result.Success.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Email.Should().Be("test1@test.com");
        _employeeRepoMock.Verify(r => r.AddAsync(It.IsAny<Employee>()), Times.Once);
    }

    // ════════════════════════════════════════════════
    // EMPLOYEE — GET ALL
    // ════════════════════════════════════════════════

    [Fact]
    public async Task GetAllEmployees_ConEmpleados_RetornaLista()
    {
        var lista = new List<EmployeeResponseDto>
        {
            new() { Id = 1, Username = "test1", Email = "test1@test.com", CompanyId = 1 },
            new() { Id = 2, Username = "test2", Email = "test2@test.com", CompanyId = 1 }
        };
        _employeeRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(lista);

        var handler = new GetAllEmployeesQueryHandler(_employeeRepoMock.Object);
        var result  = await handler.Handle(new GetAllEmployeesQuery(), CancellationToken.None);

        result.Should().HaveCount(2);
        result.Should().Contain(e => e.Username == "test1");
    }

    [Fact]
    public async Task GetAllEmployees_SinEmpleados_RetornaListaVacia()
    {
        _employeeRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<EmployeeResponseDto>());

        var handler = new GetAllEmployeesQueryHandler(_employeeRepoMock.Object);
        var result  = await handler.Handle(new GetAllEmployeesQuery(), CancellationToken.None);

        result.Should().BeEmpty();
    }

    // ════════════════════════════════════════════════
    // EMPLOYEE — GET BY ID
    // ════════════════════════════════════════════════

    [Fact]
    public async Task GetEmployeeById_IdExistente_RetornaEmpleado()
    {
        var dto = new EmployeeResponseDto { Id = 1, Username = "test1", Email = "test1@test.com" };
        _employeeRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(dto);

        var handler = new GetEmployeeByIdQueryHandler(_employeeRepoMock.Object);
        var result  = await handler.Handle(new GetEmployeeByIdQuery(1), CancellationToken.None);

        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
    }

    [Fact]
    public async Task GetEmployeeById_IdNoExistente_RetornaNull()
    {
        _employeeRepoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((EmployeeResponseDto?)null);

        var handler = new GetEmployeeByIdQueryHandler(_employeeRepoMock.Object);
        var result  = await handler.Handle(new GetEmployeeByIdQuery(999), CancellationToken.None);

        result.Should().BeNull();
    }

    // ════════════════════════════════════════════════
    // EMPLOYEE — UPDATE
    // ════════════════════════════════════════════════

    [Fact]
    public async Task UpdateEmployee_EmpleadoExistente_RetornaTrue()
    {
        var empleado = Employee.Create(1, "original@test.com", "pass", 1, 1, 1, "original");
        _employeeRepoMock.Setup(r => r.FindByIdAsync(1)).ReturnsAsync(empleado);
        _employeeRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Employee>())).Returns(Task.CompletedTask);

        var handler = new UpdateEmployeeCommandHandler(_employeeRepoMock.Object);
        var command = new UpdateEmployeeCommand(
            Id: 1, CompanyId: 1, Email: "updated@test.com", Password: "pass",
            PortalId: 1, RoleId: 1, StatusId: 1, Username: "updated",
            Name: null, Fax: null, Telephone: null, LastLogin: null, DeletedOn: null);

        var result = await handler.Handle(command, CancellationToken.None);

        result.Should().BeTrue();
        empleado.Username.Should().Be("updated");
        _employeeRepoMock.Verify(r => r.UpdateAsync(It.IsAny<Employee>()), Times.Once);
    }

    [Fact]
    public async Task UpdateEmployee_EmpleadoNoExistente_RetornaFalse()
    {
        _employeeRepoMock.Setup(r => r.FindByIdAsync(999)).ReturnsAsync((Employee?)null);

        var handler = new UpdateEmployeeCommandHandler(_employeeRepoMock.Object);
        var command = new UpdateEmployeeCommand(
            999, 1, "x@x.com", "pass", 1, 1, 1, "nadie",
            null, null, null, null, null);

        var result = await handler.Handle(command, CancellationToken.None);

        result.Should().BeFalse();
        _employeeRepoMock.Verify(r => r.UpdateAsync(It.IsAny<Employee>()), Times.Never);
    }

    // ════════════════════════════════════════════════
    // EMPLOYEE — PATCH
    // ════════════════════════════════════════════════

    [Fact]
    public async Task PatchEmployee_SoloUsername_ActualizaSoloEseCampo()
    {
        var empleado = Employee.Create(1, "original@test.com", "pass", 1, 1, 1, "original");
        _employeeRepoMock.Setup(r => r.FindByIdAsync(1)).ReturnsAsync(empleado);
        _employeeRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Employee>())).Returns(Task.CompletedTask);

        var handler = new PatchEmployeeCommandHandler(_employeeRepoMock.Object);
        var command = new PatchEmployeeCommand(
            Id: 1, CompanyId: null, Email: null, Password: null,
            PortalId: null, RoleId: null, StatusId: null,
            Username: "patcheado",
            Name: null, Fax: null, Telephone: null, LastLogin: null, DeletedOn: null);

        var result = await handler.Handle(command, CancellationToken.None);

        result.Should().BeTrue();
        empleado.Username.Should().Be("patcheado");
        empleado.Email.Should().Be("original@test.com"); // no cambió
    }

    [Fact]
    public async Task PatchEmployee_EmpleadoNoExistente_RetornaFalse()
    {
        _employeeRepoMock.Setup(r => r.FindByIdAsync(999)).ReturnsAsync((Employee?)null);

        var handler = new PatchEmployeeCommandHandler(_employeeRepoMock.Object);
        var command = new PatchEmployeeCommand(
            999, null, null, null, null, null, null, "x",
            null, null, null, null, null);

        var result = await handler.Handle(command, CancellationToken.None);

        result.Should().BeFalse();
    }

    // ════════════════════════════════════════════════
    // EMPLOYEE — DELETE
    // ════════════════════════════════════════════════

    [Fact]
    public async Task DeleteEmployee_EmpleadoExistente_RetornaTrue()
    {
        var empleado = Employee.Create(1, "del@test.com", "pass", 1, 1, 1, "todelete");
        _employeeRepoMock.Setup(r => r.FindByIdAsync(1)).ReturnsAsync(empleado);
        _employeeRepoMock.Setup(r => r.DeleteAsync(1)).Returns(Task.CompletedTask);

        var handler = new DeleteEmployeeCommandHandler(_employeeRepoMock.Object);
        var result  = await handler.Handle(new DeleteEmployeeCommand(1), CancellationToken.None);

        result.Should().BeTrue();
        _employeeRepoMock.Verify(r => r.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task DeleteEmployee_EmpleadoNoExistente_RetornaFalse()
    {
        _employeeRepoMock.Setup(r => r.FindByIdAsync(999)).ReturnsAsync((Employee?)null);

        var handler = new DeleteEmployeeCommandHandler(_employeeRepoMock.Object);
        var result  = await handler.Handle(new DeleteEmployeeCommand(999), CancellationToken.None);

        result.Should().BeFalse();
        _employeeRepoMock.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
    }

    // ════════════════════════════════════════════════
    // COMPANY — CREATE
    // ════════════════════════════════════════════════

    [Fact]
    public async Task CreateCompany_NombreNuevo_RetornaOk()
    {
        _companyRepoMock.Setup(r => r.ExistsByNameAsync("RedArbor")).ReturnsAsync(false);
        var company = Company.Create("RedArbor");
        _companyRepoMock.Setup(r => r.AddAsync(It.IsAny<Company>())).ReturnsAsync(company);

        var handler = new CreateCompanyCommandHandler(_companyRepoMock.Object);
        var result  = await handler.Handle(new CreateCompanyCommand("RedArbor"), CancellationToken.None);

        result.Success.Should().BeTrue();
        result.Data!.Name.Should().Be("RedArbor");
        _companyRepoMock.Verify(r => r.AddAsync(It.IsAny<Company>()), Times.Once);
    }

    [Fact]
    public async Task CreateCompany_NombreDuplicado_RetornaFail()
    {
        _companyRepoMock.Setup(r => r.ExistsByNameAsync("RedArbor")).ReturnsAsync(true);

        var handler = new CreateCompanyCommandHandler(_companyRepoMock.Object);
        var result  = await handler.Handle(new CreateCompanyCommand("RedArbor"), CancellationToken.None);

        result.Success.Should().BeFalse();
        result.ErrorField.Should().Be("Name");
        _companyRepoMock.Verify(r => r.AddAsync(It.IsAny<Company>()), Times.Never);
    }

    // ════════════════════════════════════════════════
    // COMPANY — GET ALL
    // ════════════════════════════════════════════════

    [Fact]
    public async Task GetAllCompanies_ConCompanias_RetornaLista()
    {
        var lista = new List<CompanyDto>
        {
            new() { Id = 1, Name = "RedArbor" },
            new() { Id = 2, Name = "Google" }
        };
        _companyRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(lista);

        var handler = new GetAllCompaniesQueryHandler(_companyRepoMock.Object);
        var result  = await handler.Handle(new GetAllCompaniesQuery(), CancellationToken.None);

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAllCompanies_SinCompanias_RetornaListaVacia()
    {
        _companyRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<CompanyDto>());

        var handler = new GetAllCompaniesQueryHandler(_companyRepoMock.Object);
        var result  = await handler.Handle(new GetAllCompaniesQuery(), CancellationToken.None);

        result.Should().BeEmpty();
    }

    // ════════════════════════════════════════════════
    // COMPANY — GET BY ID
    // ════════════════════════════════════════════════

    [Fact]
    public async Task GetCompanyById_IdExistente_RetornaCompania()
    {
        var dto = new CompanyDto { Id = 1, Name = "RedArbor" };
        _companyRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(dto);

        var handler = new GetCompaniesByIdQueryHandler(_companyRepoMock.Object);
        var result  = await handler.Handle(new GetCompaniesByIdQuery(1), CancellationToken.None);

        result.Should().NotBeNull();
        result!.Name.Should().Be("RedArbor");
    }

    [Fact]
    public async Task GetCompanyById_IdNoExistente_RetornaNull()
    {
        _companyRepoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((CompanyDto?)null);

        var handler = new GetCompaniesByIdQueryHandler(_companyRepoMock.Object);
        var result  = await handler.Handle(new GetCompaniesByIdQuery(999), CancellationToken.None);

        result.Should().BeNull();
    }

    // ════════════════════════════════════════════════
    // COMPANY — UPDATE
    // ════════════════════════════════════════════════

    [Fact]
    public async Task UpdateCompany_CompaniaExistente_ActualizaNombre()
    {
        var company = Company.Create("Original");
        _companyRepoMock.Setup(r => r.FindByIdAsync(1)).ReturnsAsync(company);
        _companyRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Company>())).Returns(Task.CompletedTask);

        var handler = new UpdateCompanyCommandHandler(_companyRepoMock.Object);
        var result  = await handler.Handle(new UpdateCompanyCommand(1, "Actualizado"), CancellationToken.None);

        result.Should().BeTrue();
        company.Name.Should().Be("Actualizado");
        _companyRepoMock.Verify(r => r.UpdateAsync(It.IsAny<Company>()), Times.Once);
    }

    [Fact]
    public async Task UpdateCompany_CompaniaNoExistente_RetornaFalse()
    {
        _companyRepoMock.Setup(r => r.FindByIdAsync(999)).ReturnsAsync((Company?)null);

        var handler = new UpdateCompanyCommandHandler(_companyRepoMock.Object);
        var result  = await handler.Handle(new UpdateCompanyCommand(999, "X"), CancellationToken.None);

        result.Should().BeFalse();
        _companyRepoMock.Verify(r => r.UpdateAsync(It.IsAny<Company>()), Times.Never);
    }

    // ════════════════════════════════════════════════
    // COMPANY — DELETE
    // ════════════════════════════════════════════════

    [Fact]
    public async Task DeleteCompany_SinEmpleados_RetornaOk()
    {
        var company = Company.Create("RedArbor");
        _companyRepoMock.Setup(r => r.FindByIdAsync(1)).ReturnsAsync(company);
        _employeeRepoMock.Setup(r => r.ExistsByCompanyIdAsync(1)).ReturnsAsync(false);
        _companyRepoMock.Setup(r => r.DeleteAsync(1)).Returns(Task.CompletedTask);

        var handler = new DeleteCompanyCommandHandler(_companyRepoMock.Object, _employeeRepoMock.Object);
        var result  = await handler.Handle(new DeleteCompanyCommand(1), CancellationToken.None);

        result.Success.Should().BeTrue();
        _companyRepoMock.Verify(r => r.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task DeleteCompany_ConEmpleados_RetornaFail()
    {
        var company = Company.Create("RedArbor");
        _companyRepoMock.Setup(r => r.FindByIdAsync(1)).ReturnsAsync(company);
        _employeeRepoMock.Setup(r => r.ExistsByCompanyIdAsync(1)).ReturnsAsync(true);

        var handler = new DeleteCompanyCommandHandler(_companyRepoMock.Object, _employeeRepoMock.Object);
        var result  = await handler.Handle(new DeleteCompanyCommand(1), CancellationToken.None);

        result.Success.Should().BeFalse();
        result.ErrorField.Should().Be("CompanyId");
        _companyRepoMock.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task DeleteCompany_CompaniaNoExistente_RetornaMissing()
    {
        _companyRepoMock.Setup(r => r.FindByIdAsync(999)).ReturnsAsync((Company?)null);

        var handler = new DeleteCompanyCommandHandler(_companyRepoMock.Object, _employeeRepoMock.Object);
        var result  = await handler.Handle(new DeleteCompanyCommand(999), CancellationToken.None);

        result.NotFound.Should().BeTrue();
        _companyRepoMock.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
    }

    // ════════════════════════════════════════════════
    // HELPERS
    // ════════════════════════════════════════════════

    private static CreateEmployeeCommand BuildCreateEmployeeCommand() =>
        new(CompanyId: 1, Email: "test1@test.com", Password: "test",
            PortalId: 1, RoleId: 1, StatusId: 1, Username: "test1",
            CreatedOn: FechaValida,
            Name: "test1", Fax: null, Telephone: null,
            LastLogin: null, DeletedOn: null);
}
