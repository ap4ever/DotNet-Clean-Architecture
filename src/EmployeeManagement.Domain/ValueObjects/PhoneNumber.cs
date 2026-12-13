using EmployeeManagement.Domain.Exceptions;

namespace EmployeeManagement.Domain.ValueObjects;

public sealed record PhoneNumber
{
    private const int MaxCountryCodeLength = 10;
    private const int MaxNumberLength = 30;

    public string CountryCode { get; private set; }
    public string Number { get; private set; }

    private PhoneNumber()
    {
        CountryCode = string.Empty;
        Number = string.Empty;
    }

    public PhoneNumber(string countryCode, string number)
    {
        if (string.IsNullOrWhiteSpace(countryCode))
        {
            throw new DomainException("Country code cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(number))
        {
            throw new DomainException("Phone number cannot be empty.");
        }

        var trimmedCountryCode = countryCode.Trim();
        if (trimmedCountryCode.Length > MaxCountryCodeLength)
        {
            throw new DomainException($"Country code cannot exceed {MaxCountryCodeLength} characters.");
        }

        var trimmedNumber = number.Trim();
        if (trimmedNumber.Length > MaxNumberLength)
        {
            throw new DomainException($"Phone number cannot exceed {MaxNumberLength} characters.");
        }

        CountryCode = trimmedCountryCode;
        Number = trimmedNumber;
    }
}
