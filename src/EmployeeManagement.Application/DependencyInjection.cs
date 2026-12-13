using EmployeeManagement.Application.Employees.CreateEmployee;
using EmployeeManagement.Application.Employees.DeleteEmployee;
using EmployeeManagement.Application.Employees.GetAllEmployees;
using EmployeeManagement.Application.Employees.GetEmployeeById;
using EmployeeManagement.Application.Employees.UpdateEmployee;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<CreateEmployeeHandler>();
        services.AddScoped<UpdateEmployeeHandler>();
        services.AddScoped<DeleteEmployeeHandler>();
        services.AddScoped<GetEmployeeByIdHandler>();
        services.AddScoped<GetAllEmployeesHandler>();

        return services;
    }
}
