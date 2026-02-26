using MediatR;
using RedArbor.Application.Common;
using RedArbor.Application.Interfaces;

namespace RedArbor.Application.Employees.Queries.GetById;

public record GetCompaniesByIdQuery(int Id) : IRequest<CompanyDto?>;

public class GetCompaniesByIdQueryHandler : IRequestHandler<GetCompaniesByIdQuery, CompanyDto?>
{
    private readonly ICompanyRepository _repository;

    public GetCompaniesByIdQueryHandler(ICompanyRepository repository)
        => _repository = repository;

    public async Task<CompanyDto?> Handle(GetCompaniesByIdQuery request,CancellationToken cancellationToken)
        => await _repository.GetByIdAsync(request.Id);
}
