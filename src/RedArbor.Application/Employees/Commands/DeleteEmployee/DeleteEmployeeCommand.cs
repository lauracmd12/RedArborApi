using MediatR;
using RedArbor.Application.Interfaces;

namespace RedArbor.Application.Employees.Commands.DeleteEmployee;

public record DeleteEmployeeCommand(int Id) : IRequest<bool>;

public class DeleteEmployeeCommandHandler : IRequestHandler<DeleteEmployeeCommand, bool>
{
    private readonly IEmployeeRepository _repository;

    public DeleteEmployeeCommandHandler(IEmployeeRepository repository) => _repository = repository;

    public async Task<bool> Handle(DeleteEmployeeCommand request,CancellationToken cancellationToken)
    {
        var employee = await _repository.FindByIdAsync(request.Id);
        if (employee is null) return false;

        await _repository.DeleteAsync(request.Id);
        return true;
    }
}
