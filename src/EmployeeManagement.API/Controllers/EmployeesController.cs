using EmployeeManagement.Application.Employees.CreateEmployee;
using EmployeeManagement.Application.Employees.DeleteEmployee;
using EmployeeManagement.Application.Employees.DTOs;
using EmployeeManagement.Application.Employees.GetAllEmployees;
using EmployeeManagement.Application.Employees.GetEmployeeById;
using EmployeeManagement.Application.Employees.UpdateEmployee;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers;

[ApiController]
[Route("api/employees")]
public sealed class EmployeesController : ControllerBase
{
    private readonly CreateEmployeeHandler _createHandler;
    private readonly UpdateEmployeeHandler _updateHandler;
    private readonly DeleteEmployeeHandler _deleteHandler;
    private readonly GetEmployeeByIdHandler _getByIdHandler;
    private readonly GetAllEmployeesHandler _getAllHandler;

    public EmployeesController(
        CreateEmployeeHandler createHandler,
        UpdateEmployeeHandler updateHandler,
        DeleteEmployeeHandler deleteHandler,
        GetEmployeeByIdHandler getByIdHandler,
        GetAllEmployeesHandler getAllHandler)
    {
        _createHandler = createHandler;
        _updateHandler = updateHandler;
        _deleteHandler = deleteHandler;
        _getByIdHandler = getByIdHandler;
        _getAllHandler = getAllHandler;
    }

    [HttpPost]
    [ProducesResponseType(typeof(EmployeeDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EmployeeDto>> Create(
        [FromBody] CreateEmployeeCommand command,
        CancellationToken cancellationToken)
    {
        var createdEmployee = await _createHandler.HandleAsync(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = createdEmployee.Id }, createdEmployee);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<EmployeeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<EmployeeDto>>> GetAll(CancellationToken cancellationToken)
    {
        var employees = await _getAllHandler.HandleAsync(cancellationToken);
        return Ok(employees);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EmployeeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmployeeDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var employee = await _getByIdHandler.HandleAsync(id, cancellationToken);
        return Ok(employee);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(EmployeeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EmployeeDto>> Update(
        int id,
        [FromBody] UpdateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateEmployeeCommand(
            id,
            request.Name,
            request.Email,
            request.Salary,
            request.Age,
            request.CountryCode,
            request.PhoneNumber);

        var updatedEmployee = await _updateHandler.HandleAsync(command, cancellationToken);
        return Ok(updatedEmployee);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _deleteHandler.HandleAsync(id, cancellationToken);
        return NoContent();
    }
}

public sealed record UpdateEmployeeRequest(
    string Name,
    string Email,
    decimal Salary,
    int Age,
    string CountryCode,
    string PhoneNumber);
