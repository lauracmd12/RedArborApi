using FluentValidation;
using MediatR;
using RedArbor.Application.Common;
using RedArbor.Application.Interfaces;
using RedArbor.Domain.Entities;

namespace RedArbor.Application.Companies.Commands.CreateCompany;

public record CreateCompanyCommand(string Name) : IRequest<Result<CompanyDto>>;

public class CreateCompanyCommandValidator : AbstractValidator<CreateCompanyCommand>
{
    public CreateCompanyCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de la compania es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre no puede superar 200 caracteres.");
    }
}

public class CreateCompanyCommandHandler : IRequestHandler<CreateCompanyCommand, Result<CompanyDto>>
{
    private readonly ICompanyRepository _repository;

    public CreateCompanyCommandHandler(ICompanyRepository repository)
        => _repository = repository;

    public async Task<Result<CompanyDto>> Handle(
        CreateCompanyCommand request,
        CancellationToken cancellationToken)
    {
        var nombreExiste = await _repository.ExistsByNameAsync(request.Name);
        if (nombreExiste)
            return Result<CompanyDto>.Fail(
                $"Ya existe una compania con el nombre '{request.Name}'.", "Name");

        var company = Company.Create(request.Name);
        var created = await _repository.AddAsync(company);

        return Result<CompanyDto>.Ok(new CompanyDto
        {
            Id = created.Id,
            Name = created.Name
        });
    }
}
