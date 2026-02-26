using FluentValidation;
using MediatR;
using RedArbor.Application.Common;
using RedArbor.Application.Interfaces;
using RedArbor.Domain.Entities;

namespace RedArbor.Application.Employees.Commands.CreateEmployee;

public record CreateEmployeeCommand(
    int CompanyId,
    string Email,
    string Password,
    int PortalId,
    int RoleId,
    int StatusId,
    string Username,
    string? Name,
    string? Fax,
    string? Telephone,
    DateTime? LastLogin,
    DateTime? DeletedOn,
    DateTime? CreatedOn
) : IRequest<Result<EmployeeDto>>;

public class CreateEmployeeCommandValidator : AbstractValidator<CreateEmployeeCommand>
{
    public CreateEmployeeCommandValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0)
            .WithMessage("CompanyId es obligatorio y debe ser mayor que 0.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email es obligatorio.")
            .EmailAddress().WithMessage("El formato del Email no es válido.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password es obligatorio.")
            .MinimumLength(4).WithMessage("Password debe tener al menos 4 caracteres.");

        RuleFor(x => x.PortalId)
            .GreaterThan(0).WithMessage("PortalId es obligatorio y debe ser mayor que 0.");

        RuleFor(x => x.RoleId)
            .GreaterThan(0).WithMessage("RoleId es obligatorio y debe ser mayor que 0.");

        RuleFor(x => x.StatusId)
            .GreaterThan(0).WithMessage("StatusId es obligatorio y debe ser mayor que 0.");

        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Username es obligatorio.");

        RuleFor(x => x.CreatedOn)
            .LessThanOrEqualTo(_ => DateTime.Now)
            .WithMessage("La fecha de creación no puede ser mayor a la fecha actual.");
    }
}



public class CreateEmployeeCommandHandler: IRequestHandler<CreateEmployeeCommand, Result<EmployeeDto>>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly ICompanyRepository _companyRepository;

    public CreateEmployeeCommandHandler(IEmployeeRepository employeeRepository, ICompanyRepository companyRepository)
    {
        _employeeRepository = employeeRepository;
        _companyRepository = companyRepository;
    }

    public async Task<Result<EmployeeDto>> Handle(CreateEmployeeCommand request,CancellationToken cancellationToken)
    {
        if (!await _companyRepository.ExistsAsync(request.CompanyId))
            return Result<EmployeeDto>.Fail(
                $"No existe una compania con ID {request.CompanyId}.", "CompanyId");

        var companyExiste = await _companyRepository.ExistsAsync(request.CompanyId);
        var employee = Employee.Create(
            companyId: request.CompanyId,
            email:     request.Email,
            password:  request.Password,
            portalId:  request.PortalId,
            roleId:    request.RoleId,
            statusId:  request.StatusId,
            username:  request.Username,
            name:      request.Name,
            fax:       request.Fax,
            telephone: request.Telephone,
            lastLogin: request.LastLogin,
            deletedOn: request.DeletedOn
        );

        var created = await _employeeRepository.AddAsync(employee);
        return Result<EmployeeDto>.Ok(ToDto(created));
    }

    private static EmployeeDto ToDto(Employee e) => new()
    {
        Id        = e.Id,
        CompanyId = e.CompanyId,
        CreatedOn = e.CreatedOn,
        DeletedOn = e.DeletedOn,
        Email     = e.Email,
        Fax       = e.Fax,
        Name      = e.Name,
        LastLogin = e.LastLogin,
        Password  = e.Password,
        PortalId  = e.PortalId,
        RoleId    = e.RoleId,
        StatusId  = e.StatusId,
        Telephone = e.Telephone,
        UpdatedOn = e.UpdatedOn,
        Username  = e.Username
    };
}
