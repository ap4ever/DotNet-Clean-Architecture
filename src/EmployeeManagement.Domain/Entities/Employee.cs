using System.Net.Mail;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.ValueObjects;

namespace EmployeeManagement.Domain.Entities;

public sealed class Employee
{
    private const int MinimumAge = 18;
    private const int MaxNameLength = 100;
    private const int MaxEmailLength = 255;

    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Email { get; private set; }
    public decimal Salary { get; private set; }
    public int Age { get; private set; }
    public PhoneNumber PhoneNumber { get; private set; }

    private Employee()
    {
        Name = string.Empty;
        Email = string.Empty;
        PhoneNumber = null!;
    }

    private Employee(string name, string email, decimal salary, int age, PhoneNumber phoneNumber)
        : this()
    {
        SetName(name);
        SetEmail(email);
        SetSalary(salary);
        SetAge(age);
        SetPhoneNumber(phoneNumber);
    }

    public static Employee Create(
        string name,
        string email,
        decimal salary,
        int age,
        PhoneNumber phoneNumber)
    {
        return new Employee(name, email, salary, age, phoneNumber);
    }

    public void Update(
        string name,
        string email,
        decimal salary,
        int age,
        PhoneNumber phoneNumber)
    {
        SetName(name);
        SetEmail(email);
        SetSalary(salary);
        SetAge(age);
        SetPhoneNumber(phoneNumber);
    }

    public void UpdateSalary(decimal salary)
    {
        SetSalary(salary);
    }

    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Employee name cannot be empty.");
        }

        var trimmedName = name.Trim();
        if (trimmedName.Length > MaxNameLength)
        {
            throw new DomainException($"Employee name cannot exceed {MaxNameLength} characters.");
        }

        Name = trimmedName;
    }

    private void SetEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new DomainException("Employee email cannot be empty.");
        }

        var trimmedEmail = email.Trim();
        if (trimmedEmail.Length > MaxEmailLength)
        {
            throw new DomainException($"Employee email cannot exceed {MaxEmailLength} characters.");
        }

        if (!MailAddress.TryCreate(trimmedEmail, out _))
        {
            throw new DomainException("Employee email format is invalid.");
        }

        Email = trimmedEmail;
    }

    private void SetSalary(decimal salary)
    {
        if (salary < 0)
        {
            throw new DomainException("Employee salary cannot be negative.");
        }

        Salary = salary;
    }

    private void SetAge(int age)
    {
        if (age < MinimumAge)
        {
            throw new DomainException($"Employee age must be at least {MinimumAge}.");
        }

        Age = age;
    }

    private void SetPhoneNumber(PhoneNumber phoneNumber)
    {
        PhoneNumber = phoneNumber ?? throw new DomainException("Employee phone number cannot be null.");
    }
}
