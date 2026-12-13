namespace EmployeeManagement.Application.Employees.CreateEmployee;

public sealed record CreateEmployeeCommand(
    string Name,
    string Email,
    decimal Salary,
    int Age,
    string CountryCode,
    string PhoneNumber);
