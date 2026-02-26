using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using RedArbor.API.Models;
using RedArbor.Application.Companies.Commands.CreateCompany;
using RedArbor.Application.Companies.Commands.DeleteCompany;
using RedArbor.Application.Companies.Commands.UpdateCompany;
using RedArbor.Application.Employees.Commands.CreateEmployee;
using RedArbor.Application.Employees.Commands.DeleteEmployee;
using RedArbor.Application.Employees.Commands.PatchEmployee;
using RedArbor.Application.Employees.Commands.UpdateEmployee;
using RedArbor.Application.Employees.Queries.GetAlls;
using RedArbor.Application.Employees.Queries.GetById;

namespace RedArbor.API.Controllers;

// Controlador de empleados con Patrón MVC.
// recibir la petición HTTP, enviarla al handler correcto via MediatR, y devolver la respuesta.

[ApiController]
[Route("api/companies")]
[Produces("application/json")]
public class CompaniesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IValidator<CreateCompanyCommand> _createValidator;
    private readonly IValidator<UpdateEmployeeCommand> _updateValidator;
    

    public CompaniesController(IMediator mediator,IValidator<CreateCompanyCommand> createValidator,IValidator<UpdateEmployeeCommand> updateValidator)
    {
        _mediator = mediator;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }
    
    // GET /api/redarbor ->Obtiene todos los empleados
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllCompaniesQuery());
        return Ok(result);
    }
    
    // GET /api/redarbor/{id} -> Obtiene un empleado por su ID
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _mediator.Send(new GetCompaniesByIdQuery(id));

        return result is null
            ? NotFound(new { message = $"Compañia con ID {id} no encontrado." })
            : Ok(result);
    }
    
    // POST /api/redarbor -> Crea un nuevo empleado
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CompanyRequest request)
    {
        var command = new CreateCompanyCommand(
            Name:      request.Name
        );

        var validacion = await _createValidator.ValidateAsync(command);
        if (!validacion.IsValid)
            return BadRequest(validacion.Errors.Select(e => new
            {
                campo = e.PropertyName,
                mensaje = e.ErrorMessage
            }));

        var created = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = created.Data!.Id }, created.Data);
    }

    
    // PUT /api/redarbor/{id} -> Actualiza un empleado existente
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(int id, [FromBody] CompanyRequest request)
    {
        var command = new UpdateCompanyCommand(
            Id:        id,
            Name:      request.Name
        );

        var success = await _mediator.Send(command);
        return success
            ? Ok(new { message = $"Compañia con ID {id} actualizado correctamente." })
            : NotFound(new { message = $"Compañia con ID {id} no encontrado." });
    }

    // DELETE /api/redarbor/{id} -> Elimina un empleado
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _mediator.Send(new DeleteCompanyCommand(id));

        if (result.NotFound)
            return NotFound(new { message = $"Compania con ID {id} no encontrada." });

        if (!result.Success)
            return BadRequest(new { campo = result.ErrorField, mensaje = result.Error });

        return Ok(new { message = $"Compania con ID {id} eliminada correctamente." });
    }
}
