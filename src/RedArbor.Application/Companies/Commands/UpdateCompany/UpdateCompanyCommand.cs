using FluentValidation;
using MediatR;
using RedArbor.Application.Interfaces;

namespace RedArbor.Application.Companies.Commands.UpdateCompany;

public record UpdateCompanyCommand(
    int Id,
    string Name
) : IRequest<bool>;

public class UpdateCompanyCommandValidator : AbstractValidator<UpdateCompanyCommand>
{
    public UpdateCompanyCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty();
    }
}

public class UpdateCompanyCommandHandler : IRequestHandler<UpdateCompanyCommand, bool>
{
    private readonly ICompanyRepository _repository;

    public UpdateCompanyCommandHandler(ICompanyRepository repository) => _repository = repository;

    public async Task<bool> Handle(UpdateCompanyCommand request, CancellationToken cancellationToken)
    {
        var Company = await _repository.FindByIdAsync(request.Id);
        if (Company is null) return false;

        Company.Update(
            name: request.Name
        );

        await _repository.UpdateAsync(Company);
        return true;
    }
}
