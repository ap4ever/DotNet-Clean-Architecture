namespace EmployeeManagement.Application.Employees.UpdateEmployee;

public sealed record UpdateEmployeeCommand(
    int Id,
    string Name,
    string Email,
    decimal Salary,
    int Age,
    string CountryCode,
    string PhoneNumber);
