using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Application.Employees.DTOs;

public sealed record EmployeeDto(
    int Id,
    string Name,
    string Email,
    decimal Salary,
    int Age,
    string CountryCode,
    string PhoneNumber)
{
    public static EmployeeDto FromEntity(Employee employee)
    {
        return new EmployeeDto(
            employee.Id,
            employee.Name,
            employee.Email,
            employee.Salary,
            employee.Age,
            employee.PhoneNumber.CountryCode,
            employee.PhoneNumber.Number);
    }
}
