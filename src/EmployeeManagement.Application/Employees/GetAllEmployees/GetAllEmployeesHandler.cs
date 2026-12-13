using EmployeeManagement.Application.Employees.DTOs;
using EmployeeManagement.Application.Interfaces;

namespace EmployeeManagement.Application.Employees.GetAllEmployees;

public sealed class GetAllEmployeesHandler
{
    private readonly IEmployeeRepository _employeeRepository;

    public GetAllEmployeesHandler(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<IReadOnlyList<EmployeeDto>> HandleAsync(CancellationToken cancellationToken = default)
    {
        var employees = await _employeeRepository.GetAllAsync(cancellationToken);

        return employees
            .Select(EmployeeDto.FromEntity)
            .ToList();
    }
}
