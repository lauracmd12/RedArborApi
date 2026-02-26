using FluentAssertions;
using RedArbor.Domain.Entities;
using Xunit;

namespace RedArbor.UnitTests.Handlers;

/// <summary>
/// Pruebas de la entidad Employee.
/// Verifica que las reglas de dominio (guardas) funcionen correctamente.
/// </summary>
public class EmployeeEntityTests
{

    // ════════════════════════════════════════════════
    // CREATE
    // ════════════════════════════════════════════════

    [Fact]
    public void Create_ConDatosValidos_RetornaEmpleado()
    {
        var empleado = Employee.Create(1, "test@test.com", "password", 1, 1, 1, "testuser");

        empleado.Should().NotBeNull();
        empleado.Email.Should().Be("test@test.com");
        empleado.Username.Should().Be("testuser");
        empleado.CompanyId.Should().Be(1);
        empleado.CreatedOn.Should().BeCloseTo(DateTime.Now, TimeSpan.FromHours(6));
        empleado.UpdatedOn.Should().BeNull();
    }

    [Fact]
    public void Create_EmailSeNormaliza_EnMinusculas()
    {
        var empleado = Employee.Create(1, "TEST@TEST.COM", "pass", 1, 1, 1, "user");
        empleado.Email.Should().Be("test@test.com");
    }

    [Fact]
    public void Create_UsernameSeNormaliza_SinEspacios()
    {
        var empleado = Employee.Create(1, "test@test.com", "pass", 1, 1, 1, "  user  ");
        empleado.Username.Should().Be("user");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Create_CompanyIdInvalido_LanzaArgumentException(int companyId)
    {
        var accion = () => Employee.Create(companyId, "email@test.com", "pass", 1, 1, 1, "user");
        accion.Should().Throw<ArgumentException>().WithMessage("*CompanyId*");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_EmailVacio_LanzaArgumentException(string email)
    {
        var accion = () => Employee.Create(1, email, "pass", 1, 1, 1, "user");
        accion.Should().Throw<ArgumentException>().WithMessage("*Email*");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_PasswordVacio_LanzaArgumentException(string password)
    {
        var accion = () => Employee.Create(1, "email@test.com", password, 1, 1, 1, "user");
        accion.Should().Throw<ArgumentException>().WithMessage("*Password*");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_UsernameVacio_LanzaArgumentException(string username)
    {
        var accion = () => Employee.Create(1, "email@test.com", "pass", 1, 1, 1, username);
        accion.Should().Throw<ArgumentException>().WithMessage("*Username*");
    }

    // ════════════════════════════════════════════════
    // UPDATE
    // ════════════════════════════════════════════════

    [Fact]
    public void Update_ConDatosValidos_ActualizaCamposYSetaUpdatedOn()
    {
        var empleado = Employee.Create(1, "original@test.com", "pass", 1, 1, 1, "original");

        empleado.Update(2, "actualizado@test.com", "newpass", 2, 2, 2, "actualizado");

        empleado.Email.Should().Be("actualizado@test.com");
        empleado.Username.Should().Be("actualizado");
        empleado.CompanyId.Should().Be(2);
        empleado.UpdatedOn.Should().NotBeNull();
        empleado.UpdatedOn.Should().BeCloseTo(DateTime.Now, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Update_CompanyIdInvalido_LanzaArgumentException()
    {
        var empleado = Employee.Create(1, "test@test.com", "pass", 1, 1, 1, "user");
        var accion   = () => empleado.Update(0, "test@test.com", "pass", 1, 1, 1, "user");
        accion.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Update_EmailVacio_LanzaArgumentException()
    {
        var empleado = Employee.Create(1, "test@test.com", "pass", 1, 1, 1, "user");
        var accion   = () => empleado.Update(1, "", "pass", 1, 1, 1, "user");
        accion.Should().Throw<ArgumentException>().WithMessage("*Email*");
    }

    // ════════════════════════════════════════════════
    // PATCH
    // ════════════════════════════════════════════════

    [Fact]
    public void Patch_SoloUsername_ActualizaUsernameYSetaUpdatedOn()
    {
        var empleado = Employee.Create(1, "test@test.com", "pass", 1, 1, 1, "original");

        empleado.Patch(username: "nuevo");

        empleado.Username.Should().Be("nuevo");
        empleado.Email.Should().Be("test@test.com"); // no cambia
        empleado.CompanyId.Should().Be(1);           // no cambia
        empleado.UpdatedOn.Should().NotBeNull();
    }

    [Fact]
    public void Patch_SoloEmail_ActualizaEmailYNormalizaMinusculas()
    {
        var empleado = Employee.Create(1, "test@test.com", "pass", 1, 1, 1, "user");

        empleado.Patch(email: "NUEVO@TEST.COM");

        empleado.Email.Should().Be("nuevo@test.com");
        empleado.Username.Should().Be("user"); // no cambia
    }

    [Fact]
    public void Patch_CamposNull_NoModificaNada()
    {
        var empleado = Employee.Create(1, "test@test.com", "pass", 1, 1, 1, "user");

        // Patch sin pasar nada
        empleado.Patch();

        empleado.Email.Should().Be("test@test.com");
        empleado.Username.Should().Be("user");
        empleado.CompanyId.Should().Be(1);
    }

    [Fact]
    public void Patch_CompanyIdInvalido_LanzaArgumentException()
    {
        var empleado = Employee.Create(1, "test@test.com", "pass", 1, 1, 1, "user");
        var accion   = () => empleado.Patch(companyId: 0);
        accion.Should().Throw<ArgumentException>().WithMessage("*CompanyId*");
    }

    [Fact]
    public void Patch_EmailVacio_LanzaArgumentException()
    {
        var empleado = Employee.Create(1, "test@test.com", "pass", 1, 1, 1, "user");
        var accion   = () => empleado.Patch(email: "");
        accion.Should().Throw<ArgumentException>().WithMessage("*email*");
    }
}
