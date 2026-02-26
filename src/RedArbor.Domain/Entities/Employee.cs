namespace RedArbor.Domain.Entities;

/// 
/// Employee - Aggregate Root (DDD)
/// Encapsula las reglas de negocio y valida que los datos
/// siempre sean consistentes antes de persistirlos.
/// 
public class Employee
{
    public int Id { get; private set; }
    public int CompanyId { get; private set; }
    public DateTime CreatedOn { get; private set; }
    public DateTime? DeletedOn { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string? Fax { get; private set; }
    public string? Name { get; private set; }
    public DateTime? LastLogin { get; private set; }
    public string Password { get; private set; } = string.Empty;
    public int PortalId { get; private set; }
    public int RoleId { get; private set; }
    public int StatusId { get; private set; }
    public string? Telephone { get; private set; }
    public DateTime? UpdatedOn { get; private set; }
    public string Username { get; private set; } = string.Empty;

    // Constructor privado — solo EF Core puede usarlo internamente
    private Employee() { }

    /// Valida los campos obligatorios antes de crear el objeto.
    public static Employee Create(
        int companyId,
        string email,
        string password,
        int portalId,
        int roleId,
        int statusId,
        string username,
        string? name = null,
        string? fax = null,
        string? telephone = null,
        DateTime? lastLogin = null,
        DateTime? deletedOn = null)
    {
        // Guardas de dominio — validan invariantes
        if (companyId <= 0)
            throw new ArgumentException("CompanyId debe ser mayor que cero.", nameof(companyId));
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email es obligatorio.", nameof(email));
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Password es obligatorio.", nameof(password));
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username es obligatorio.", nameof(username));

        return new Employee
        {
            CompanyId = companyId,
            Email     = email.Trim().ToLowerInvariant(),
            Password  = password,
            PortalId  = portalId,
            RoleId    = roleId,
            StatusId  = statusId,
            Username  = username.Trim(),
            Name      = name,
            Fax       = fax,
            Telephone = telephone,
            LastLogin = lastLogin,
            DeletedOn = deletedOn,
            CreatedOn = DateTime.Now.AddHours(-3)
        };
    }

    /// Actualiza los datos del empleado manteniendo las mismas validaciones.
    public void Update(
        int companyId,
        string email,
        string password,
        int portalId,
        int roleId,
        int statusId,
        string username,
        string? name = null,
        string? fax = null,
        string? telephone = null,
        DateTime? lastLogin = null,
        DateTime? deletedOn = null)
    {
        if (companyId <= 0)
            throw new ArgumentException("CompanyId debe ser mayor que cero.", nameof(companyId));
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email es obligatorio.", nameof(email));
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Password es obligatorio.", nameof(password));
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username es obligatorio.", nameof(username));

        CompanyId = companyId;
        Email     = email.Trim().ToLowerInvariant();
        Password  = password;
        PortalId  = portalId;
        RoleId    = roleId;
        StatusId  = statusId;
        Username  = username.Trim();
        Name      = name;
        Fax       = fax;
        Telephone = telephone;
        LastLogin = lastLogin;
        DeletedOn = deletedOn;
        UpdatedOn = DateTime.Now;
    }

    /// Actualizacion parcial — solo modifica los campos que lleguen con valor.
    /// Si un campo es null, mantiene el valor que ya tenia la entidad.
    public void Patch(
        int? companyId = null,
        string? email = null,
        string? password = null,
        int? portalId = null,
        int? roleId = null,
        int? statusId = null,
        string? username = null,
        string? name = null,
        string? fax = null,
        string? telephone = null,
        DateTime? lastLogin = null,
        DateTime? deletedOn = null)
    {
        if (companyId.HasValue)
        {
            if (companyId.Value <= 0)
                throw new ArgumentException("CompanyId debe ser mayor que cero.", nameof(companyId));
            CompanyId = companyId.Value;
        }
        if (email is not null)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email no puede ser vacio.", nameof(email));
            Email = email.Trim().ToLowerInvariant();
        }
        if (password is not null)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password no puede ser vacio.", nameof(password));
            Password = password;
        }
        if (portalId.HasValue) PortalId = portalId.Value;
        if (roleId.HasValue) RoleId = roleId.Value;
        if (statusId.HasValue) StatusId = statusId.Value;
        if (username is not null)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username no puede ser vacio.", nameof(username));
            Username = username.Trim();
        }
        if (name is not null) Name = name;
        if (fax is not null) Fax = fax;
        if (telephone is not null) Telephone = telephone;
        if (lastLogin.HasValue) LastLogin = lastLogin;
        if (deletedOn.HasValue) DeletedOn = deletedOn;
        UpdatedOn = DateTime.Now;
    }
}
