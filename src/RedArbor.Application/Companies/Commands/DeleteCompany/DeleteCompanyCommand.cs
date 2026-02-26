using MediatR;
using RedArbor.Application.Common;
using RedArbor.Application.Interfaces;

namespace RedArbor.Application.Companies.Commands.DeleteCompany;

public record DeleteCompanyCommand(int Id) : IRequest<Result>;

public class DeleteCompanyCommandHandler : IRequestHandler<DeleteCompanyCommand, Result>
{
    private readonly ICompanyRepository _repository;
    private readonly IEmployeeRepository _employeeRepository;

    public DeleteCompanyCommandHandler(ICompanyRepository repository, IEmployeeRepository employeeRepository)
    {
        _repository = repository;
        _employeeRepository = employeeRepository;
    }

    public async Task<Result> Handle(DeleteCompanyCommand request,CancellationToken cancellationToken)
    {
        var Company = await _repository.FindByIdAsync(request.Id);
        if (Company is null) return Result.Missing();

        var tieneEmpleados = await _employeeRepository.ExistsByCompanyIdAsync(request.Id);
        if (tieneEmpleados)
            return Result.Fail(
                $"No se puede eliminar la compania porque tiene empleados asignados.",
                "CompanyId");

        await _repository.DeleteAsync(request.Id);
        return Result.Ok();
    }
}
