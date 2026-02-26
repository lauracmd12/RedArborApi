using FluentValidation;
using MediatR;
using RedArbor.Application.Interfaces;

namespace RedArbor.Application.Employees.Commands.PatchEmployee;

public record PatchEmployeeCommand(
    int Id,
    int? CompanyId,
    string? Email,
    string? Password,
    int? PortalId,
    int? RoleId,
    int? StatusId,
    string? Username,
    string? Name,
    string? Fax,
    string? Telephone,
    DateTime? LastLogin,
    DateTime? DeletedOn
) : IRequest<bool>;

public class PatchEmployeeCommandValidator : AbstractValidator<PatchEmployeeCommand>
{
    public PatchEmployeeCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        // Solo valida Email si llegó con valor
        When(x => x.Email is not null, () =>
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email no puede ser vacío.")
                .EmailAddress().WithMessage("El formato del Email no es válido.");
        });

        // Solo valida Password si llegó con valor
        When(x => x.Password is not null, () =>
        {
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password no puede ser vacío.")
                .MinimumLength(4).WithMessage("Password debe tener al menos 4 caracteres.");
        });

        // Solo valida CompanyId si llegó con valor
        When(x => x.CompanyId is not null, () =>
        {
            RuleFor(x => x.CompanyId)
                .GreaterThan(0).WithMessage("CompanyId debe ser mayor que 0.");
        });

        When(x => x.PortalId is not null, () =>
        {
            RuleFor(x => x.PortalId).GreaterThan(0);
        });

        When(x => x.RoleId is not null, () =>
        {
            RuleFor(x => x.RoleId).GreaterThan(0);
        });

        When(x => x.StatusId is not null, () =>
        {
            RuleFor(x => x.StatusId).GreaterThan(0);
        });

        When(x => x.Username is not null, () =>
        {
            RuleFor(x => x.Username).NotEmpty().WithMessage("Username no puede ser vacío.");
        });
    }
}

public class PatchEmployeeCommandHandler : IRequestHandler<PatchEmployeeCommand, bool>
{
    private readonly IEmployeeRepository _repository;

    public PatchEmployeeCommandHandler(IEmployeeRepository repository)
        => _repository = repository;

    public async Task<bool> Handle(
        PatchEmployeeCommand request,
        CancellationToken cancellationToken)
    {
        // Busca el empleado actual en la base de datos
        var employee = await _repository.FindByIdAsync(request.Id);
        if (employee is null) return false;

        // Solo aplica los campos que llegaron con valor
        // Si el campo es null en el request → mantiene el valor actual de la entidad
        employee.Patch(
            companyId: request.CompanyId,
            email: request.Email,
            password: request.Password,
            portalId: request.PortalId,
            roleId: request.RoleId,
            statusId: request.StatusId,
            username: request.Username,
            name: request.Name,
            fax: request.Fax,
            telephone: request.Telephone,
            lastLogin: request.LastLogin,
            deletedOn: request.DeletedOn
        );

        await _repository.UpdateAsync(employee);
        return true;
    }
}