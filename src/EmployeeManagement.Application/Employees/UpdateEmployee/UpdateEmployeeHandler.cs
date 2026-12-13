using EmployeeManagement.Application.Employees.DTOs;
using EmployeeManagement.Application.Exceptions;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.ValueObjects;

namespace EmployeeManagement.Application.Employees.UpdateEmployee;

public sealed class UpdateEmployeeHandler
{
    private readonly IEmployeeRepository _employeeRepository;

    public UpdateEmployeeHandler(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<EmployeeDto> HandleAsync(
        UpdateEmployeeCommand command,
        CancellationToken cancellationToken = default)
    {
        var employee = await _employeeRepository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Employee), command.Id);

        var emailToCheck = command.Email?.Trim() ?? string.Empty;
        if (!string.IsNullOrEmpty(emailToCheck) &&
            await _employeeRepository.EmailExistsAsync(emailToCheck, command.Id, cancellationToken))
        {
            throw new DuplicateEmailException(emailToCheck);
        }

        var phoneNumber = new PhoneNumber(command.CountryCode, command.PhoneNumber);
        employee.Update(
            command.Name,
            command.Email ?? string.Empty,
            command.Salary,
            command.Age,
            phoneNumber);

        await _employeeRepository.UpdateAsync(employee, cancellationToken);

        return EmployeeDto.FromEntity(employee);
    }
}
