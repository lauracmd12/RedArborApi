using FluentAssertions;
using RedArbor.Domain.Entities;
using Xunit;

namespace RedArbor.UnitTests.Handlers;

/// <summary>
/// Pruebas de la entidad Company.
/// </summary>
public class CatalogEntityTests
{
    [Fact]
    public void Company_Create_ConNombreValido_RetornaCompania()
    {
        var company = Company.Create("RedArbor");

        company.Should().NotBeNull();
        company.Name.Should().Be("RedArbor");
    }

    [Fact]
    public void Company_Create_NombreSeNormaliza_SinEspacios()
    {
        var company = Company.Create("  RedArbor  ");
        company.Name.Should().Be("RedArbor");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Company_Create_NombreVacio_LanzaArgumentException(string nombre)
    {
        var accion = () => Company.Create(nombre);
        accion.Should().Throw<ArgumentException>().WithMessage("*name*");
    }

    [Fact]
    public void Company_Update_ConNombreValido_ActualizaNombre()
    {
        var company = Company.Create("Original");

        company.Update("Actualizado");

        company.Name.Should().Be("Actualizado");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Company_Update_NombreVacio_LanzaArgumentException(string nombre)
    {
        var company = Company.Create("RedArbor");
        var accion  = () => company.Update(nombre);
        accion.Should().Throw<ArgumentException>();
    }
}
