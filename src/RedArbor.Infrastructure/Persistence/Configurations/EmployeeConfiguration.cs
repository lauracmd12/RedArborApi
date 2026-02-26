using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RedArbor.Domain.Entities;

namespace RedArbor.Infrastructure.Persistence.Configurations;


public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("Employees");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id)
               .ValueGeneratedOnAdd(); // AUTOINCREMENT en SQLite

        // Campos obligatorios (NOT NULL)
        builder.Property(e => e.CompanyId).IsRequired();
        builder.Property(e => e.Email).IsRequired().HasMaxLength(256);
        builder.Property(e => e.Password).IsRequired().HasMaxLength(512);
        builder.Property(e => e.PortalId).IsRequired();
        builder.Property(e => e.RoleId).IsRequired();
        builder.Property(e => e.StatusId).IsRequired();
        builder.Property(e => e.Username).IsRequired().HasMaxLength(100);
        builder.Property(e => e.CreatedOn).IsRequired();

        // Campos opcionales (nullable)
        builder.Property(e => e.Name).HasMaxLength(200);
        builder.Property(e => e.Fax).HasMaxLength(50);
        builder.Property(e => e.Telephone).HasMaxLength(50);
        builder.Property(e => e.UpdatedOn);
        builder.Property(e => e.DeletedOn);
        builder.Property(e => e.LastLogin);

        // Índices únicos
        builder.HasIndex(e => e.Email).IsUnique();
        builder.HasIndex(e => e.Username).IsUnique();
    }
}
