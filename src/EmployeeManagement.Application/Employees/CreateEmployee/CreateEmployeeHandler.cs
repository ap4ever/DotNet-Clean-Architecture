using EmployeeManagement.Application.Employees.DTOs;
using EmployeeManagement.Application.Exceptions;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.ValueObjects;

namespace EmployeeManagement.Application.Employees.CreateEmployee;

public sealed class CreateEmployeeHandler
{
    private readonly IEmployeeRepository _employeeRepository;

    public CreateEmployeeHandler(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<EmployeeDto> HandleAsync(
        CreateEmployeeCommand command,
        CancellationToken cancellationToken = default)
    {
        var emailToCheck = command.Email?.Trim() ?? string.Empty;
        if (!string.IsNullOrEmpty(emailToCheck) &&
            await _employeeRepository.EmailExistsAsync(emailToCheck, cancellationToken))
        {
            throw new DuplicateEmailException(emailToCheck);
        }

        var phoneNumber = new PhoneNumber(command.CountryCode, command.PhoneNumber);
        var employee = Employee.Create(
            command.Name,
            command.Email ?? string.Empty,
            command.Salary,
            command.Age,
            phoneNumber);

        await _employeeRepository.AddAsync(employee, cancellationToken);

        return EmployeeDto.FromEntity(employee);
    }
}
