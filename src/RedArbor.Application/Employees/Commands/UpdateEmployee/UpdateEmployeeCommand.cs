using FluentValidation;
using MediatR;
using RedArbor.Application.Interfaces;

namespace RedArbor.Application.Employees.Commands.UpdateEmployee;

public record UpdateEmployeeCommand(
    int Id,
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
    DateTime? DeletedOn
) : IRequest<bool>;

public class UpdateEmployeeCommandValidator : AbstractValidator<UpdateEmployeeCommand>
{
    public UpdateEmployeeCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId es obligatorio.");
        RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Email válido es obligatorio.");
        RuleFor(x => x.Password).NotEmpty().MinimumLength(4);
        RuleFor(x => x.PortalId).GreaterThan(0);
        RuleFor(x => x.RoleId).GreaterThan(0);
        RuleFor(x => x.StatusId).GreaterThan(0);
        RuleFor(x => x.Username).NotEmpty();
    }
}

public class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommand, bool>
{
    private readonly IEmployeeRepository _repository;

    public UpdateEmployeeCommandHandler(IEmployeeRepository repository) => _repository = repository;

    public async Task<bool> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = await _repository.FindByIdAsync(request.Id);
        if (employee is null) return false;

        employee.Update(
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

        await _repository.UpdateAsync(employee);
        return true;
    }
}
