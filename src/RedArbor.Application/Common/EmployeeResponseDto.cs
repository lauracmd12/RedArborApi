namespace RedArbor.Application.Common;

/// 
/// DTO de lectura — lo que la API devuelve al cliente.
/// Desacopla la entidad de dominio de la capa de presentación.
/// Dapper mapea las columnas de SQLite directamente a esta clase.
/// 
public class EmployeeResponseDto
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string NameCompany { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; }
    public DateTime? DeletedOn { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? Fax { get; set; }
    public string? Name { get; set; }
    public DateTime? LastLogin { get; set; }
    public string Password { get; set; } = string.Empty;
    public int PortalId { get; set; }
    public int RoleId { get; set; }
    public int StatusId { get; set; }
    public string? Telephone { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string Username { get; set; } = string.Empty;
}
