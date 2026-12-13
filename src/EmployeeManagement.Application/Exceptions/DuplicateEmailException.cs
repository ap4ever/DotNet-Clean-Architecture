namespace EmployeeManagement.Application.Exceptions;

public sealed class DuplicateEmailException : ApplicationException
{
    public DuplicateEmailException(string email)
        : base($"An employee with email '{email}' already exists.")
    {
    }
}
