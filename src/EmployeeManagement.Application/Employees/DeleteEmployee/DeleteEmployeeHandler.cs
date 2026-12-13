using EmployeeManagement.Application.Exceptions;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Application.Employees.DeleteEmployee;

public sealed class DeleteEmployeeHandler
{
    private readonly IEmployeeRepository _employeeRepository;

    public DeleteEmployeeHandler(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task HandleAsync(int id, CancellationToken cancellationToken = default)
    {
        var employee = await _employeeRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Employee), id);

        await _employeeRepository.DeleteAsync(employee, cancellationToken);
    }
}
