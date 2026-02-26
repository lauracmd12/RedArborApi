namespace RedArbor.Domain.Entities;

public class Company
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;

    // Constructor privado — solo EF Core puede usarlo internamente
    private Company() { }

    /// Valida los campos obligatorios antes de crear el objeto.
    public static Company Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name es obligatorio.", nameof(name));

        return new Company
        {
            Name = name.Trim()
        };
    }

    /// Actualiza los datos del empleado manteniendo las mismas validaciones.
    public void Update(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name es obligatorio.", nameof(name));

        Name = name;
    }
}
