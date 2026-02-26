using MediatR;
using RedArbor.Application.Common;
using RedArbor.Application.Interfaces;

namespace RedArbor.Application.Employees.Queries.GetById;

public record GetEmployeeByIdQuery(int Id) : IRequest<EmployeeResponseDto?>;

public class GetEmployeeByIdQueryHandler: IRequestHandler<GetEmployeeByIdQuery, EmployeeResponseDto?>
{
    private readonly IEmployeeRepository _repository;

    public GetEmployeeByIdQueryHandler(IEmployeeRepository repository)
        => _repository = repository;

    public async Task<EmployeeResponseDto?> Handle(GetEmployeeByIdQuery request,CancellationToken cancellationToken)
        => await _repository.GetByIdAsync(request.Id);
}
