using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using RedArbor.API.Models;
using RedArbor.Application.Common;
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
[Route("api/employees")]
[Produces("application/json")]
public class EmployeeController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IValidator<CreateEmployeeCommand> _createValidator;
    private readonly IValidator<UpdateEmployeeCommand> _updateValidator;
    private readonly IValidator<PatchEmployeeCommand> _patchValidator;
    

    public EmployeeController(IMediator mediator,IValidator<CreateEmployeeCommand> createValidator,IValidator<UpdateEmployeeCommand> updateValidator,
        IValidator<PatchEmployeeCommand> patchValidator)
    {
        _mediator = mediator;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _patchValidator = patchValidator;
    }
    
    // GET /api/redarbor ->Obtiene todos los empleados
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllEmployeesQuery());
        return Ok(result);
    }
    
    // GET /api/redarbor/{id} -> Obtiene un empleado por su ID
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _mediator.Send(new GetEmployeeByIdQuery(id));

        return result is null
            ? NotFound(new { message = $"Empleado con ID {id} no encontrado." })
            : Ok(result);
    }
    
    // POST /api/redarbor -> Crea un nuevo empleado
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] EmployeeRequest request)
    {
        var command = new CreateEmployeeCommand(
            CompanyId: request.CompanyId,
            Email:     request.Email,
            Password:  request.Password,
            PortalId:  request.PortalId,
            RoleId:    request.RoleId,
            StatusId:  request.StatusId,
            Username:  request.Username,
            Name:      request.Name,
            Fax:       request.Fax,
            Telephone: request.Telephone,
            LastLogin: request.Lastlogin,
            DeletedOn: request.DeletedOn,
            CreatedOn: request.CreatedOn
        );

        var validacion = await _createValidator.ValidateAsync(command);
        if (!validacion.IsValid)
            return BadRequest(validacion.Errors.Select(e => new
            {
                campo = e.PropertyName,
                mensaje = e.ErrorMessage
            }));
       
        var created = await _mediator.Send(command);
        if (!created.Success)
            return BadRequest(new
            {
                campo = created.ErrorField,
                mensaje = created.Error
            });
        return CreatedAtAction(nameof(GetById), new { id = created.Data!.Id }, created.Data);
    }

    
    // PUT /api/redarbor/{id} -> Actualiza un empleado existente
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(int id, [FromBody] EmployeeRequest request)
    {
        var command = new UpdateEmployeeCommand(
            Id:        id,
            CompanyId: request.CompanyId,
            Email:     request.Email,
            Password:  request.Password,
            PortalId:  request.PortalId,
            RoleId:    request.RoleId,
            StatusId:  request.StatusId,
            Username:  request.Username,
            Name:      request.Name,
            Fax:       request.Fax,
            Telephone: request.Telephone,
            LastLogin: request.Lastlogin,
            DeletedOn: request.DeletedOn
        );

        var validacion = await _updateValidator.ValidateAsync(command);
        if (!validacion.IsValid)
            return BadRequest(validacion.Errors.Select(e => new
            {
                campo = e.PropertyName,
                mensaje = e.ErrorMessage
            }));

        var success = await _mediator.Send(command);
        return success
            ? Ok(new { message = $"Empleado con ID {id} actualizado correctamente." })
            : NotFound(new { message = $"Empleado con ID {id} no encontrado." });
    }

    ///PATCH /api/redarbor/{id} -> Actualiza parcialmente un empleado — solo los campos enviados
    [HttpPatch("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Patch(int id, [FromBody] PatchEmployeeRequest request)
    {
        var command = new PatchEmployeeCommand(
            Id: id,
            CompanyId: request.CompanyId,
            Email: request.Email,
            Password: request.Password,
            PortalId: request.PortalId,
            RoleId: request.RoleId,
            StatusId: request.StatusId,
            Username: request.Username,
            Name: request.Name,
            Fax: request.Fax,
            Telephone: request.Telephone,
            LastLogin: request.Lastlogin,
            DeletedOn: request.DeletedOn
        );

        var validacion = await _patchValidator.ValidateAsync(command);
        if (!validacion.IsValid)
            return BadRequest(validacion.Errors.Select(e => new
            {
                campo = e.PropertyName,
                mensaje = e.ErrorMessage
            }));

        var success = await _mediator.Send(command);
        return success
            ? Ok(new { message = $"Empleado con ID {id} actualizado correctamente." })
            : NotFound(new { message = $"Empleado con ID {id} no encontrado." });
    }

    // DELETE /api/redarbor/{id} -> Elimina un empleado
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _mediator.Send(new DeleteEmployeeCommand(id));

        return success
            ? Ok(new { message = $"Empleado con ID {id} eliminado correctamente." })
            : NotFound(new { message = $"Empleado con ID {id} no encontrado." });
    }
}
