using MiniBank.Domain.Exceptions;

namespace MiniBank.Domain.Entities;

public class Customer
{
    public Guid Id { get; private set; }
    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public DateOnly DateOfBirth { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Customer() { }

    public static Customer Create(string firstName, string lastName, string email, DateOnly dateOfBirth)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new InvalidCustomerException("Le prénom du client est obligatoire.");

        if (string.IsNullOrWhiteSpace(lastName))
            throw new InvalidCustomerException("Le nom du client est obligatoire.");

        if (string.IsNullOrWhiteSpace(email))
            throw new InvalidCustomerException("L'adresse e-mail du client est obligatoire.");

        if (dateOfBirth > DateOnly.FromDateTime(DateTime.UtcNow))
            throw new InvalidCustomerException("La date de naissance ne peut pas être dans le futur.");

        return new Customer
        {
            Id = Guid.NewGuid(),
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            Email = email.Trim(),
            DateOfBirth = dateOfBirth,
            CreatedAt = DateTime.UtcNow
        };
    }

    public bool IsAdult => IsAdultOn(DateOnly.FromDateTime(DateTime.UtcNow));

    public bool IsAdultOn(DateOnly date)
    {
        var eighteenthBirthday = DateOfBirth.AddYears(18);
        return date >= eighteenthBirthday;
    }
}
