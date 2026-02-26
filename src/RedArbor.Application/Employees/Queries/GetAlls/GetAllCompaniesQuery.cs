using MediatR;
using RedArbor.Application.Common;
using RedArbor.Application.Interfaces;

namespace RedArbor.Application.Employees.Queries.GetAlls;

public record GetAllCompaniesQuery : IRequest<IEnumerable<CompanyDto>>;

public class GetAllCompaniesQueryHandler : IRequestHandler<GetAllCompaniesQuery, IEnumerable<CompanyDto>>
{
    private readonly ICompanyRepository _repository;

    public GetAllCompaniesQueryHandler(ICompanyRepository repository) => _repository = repository;

    public async Task<IEnumerable<CompanyDto>> Handle(GetAllCompaniesQuery request,CancellationToken cancellationToken)
        => await _repository.GetAllAsync();
}
