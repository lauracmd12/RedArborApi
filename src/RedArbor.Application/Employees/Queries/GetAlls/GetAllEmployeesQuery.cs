using MediatR;
using RedArbor.Application.Common;
using RedArbor.Application.Interfaces;

namespace RedArbor.Application.Employees.Queries.GetAlls;

public record GetAllEmployeesQuery : IRequest<IEnumerable<EmployeeResponseDto>>;

public class GetAllEmployeesQueryHandler : IRequestHandler<GetAllEmployeesQuery, IEnumerable<EmployeeResponseDto>>
{
    private readonly IEmployeeRepository _repository;

    public GetAllEmployeesQueryHandler(IEmployeeRepository repository) => _repository = repository;

    public async Task<IEnumerable<EmployeeResponseDto>> Handle(GetAllEmployeesQuery request,CancellationToken cancellationToken)
        => await _repository.GetAllAsync();
}
