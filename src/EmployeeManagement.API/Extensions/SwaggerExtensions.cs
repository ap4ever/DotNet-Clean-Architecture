using Microsoft.OpenApi;

namespace EmployeeManagement.API.Extensions;

public static class SwaggerExtensions
{
    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Employee Management API",
                Version = "v1",
                Description = "Clean Architecture Employee Management System API built with .NET 10 and EF Core 10."
            });
        });

        return services;
    }

    public static WebApplication UseSwaggerDocumentation(this WebApplication app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "Employee Management API v1");
            options.RoutePrefix = "swagger";
            options.DocumentTitle = "Employee Management API - Swagger UI";
        });

        return app;
    }

    public static WebApplication MapSwaggerDefaultRedirect(this WebApplication app)
    {
        app.MapGet("/", () => Results.Redirect("/swagger"))
            .ExcludeFromDescription();

        return app;
    }
}
