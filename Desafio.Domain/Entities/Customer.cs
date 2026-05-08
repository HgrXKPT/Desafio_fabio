using Desafio.Domain.ValueObjects.Customer;
using Desafio.SharedKernel.Base;

namespace Desafio.Domain.Entities;

public sealed class Customer : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public CustomerEmail Email { get; private set; } = null!;
    public DateTime BirthDate { get; private set; }
    public CustomerCpf Cpf { get; private set; } = null!;

    #region Constructs

    private Customer() { }

    private Customer(string name, CustomerEmail email, DateTime birthDate, CustomerCpf cpf)
    {
        Name = name;
        Email = email;
        BirthDate = birthDate;
        Cpf = cpf;
    }

    #endregion

    #region Methods

    public static Customer NewCustomer(string name, string email, DateTime birthDate, string cpf)
    {
        NameValidate(name);
        BirthDateValidate(birthDate);
        return new Customer(
            name,
            CustomerEmail.NewEmail(email),
            birthDate,
            CustomerCpf.NewCpf(cpf));
    }

    #endregion

    #region ValidateMethods

    private static void NameValidate(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty", nameof(name));
        if (name.Length > 255)
            throw new ArgumentException("Name cannot be longer than 255 characters", nameof(name));
    }

    private static void BirthDateValidate(DateTime birthDate)
    {
        if (birthDate == DateTime.MinValue)
            throw new ArgumentException("Birth date must be provided.", nameof(birthDate));
        if (birthDate > DateTime.Now)
            throw new ArgumentException("Birth date cannot be in the future.", nameof(birthDate));
        if (birthDate > DateTime.Today.AddYears(-18))
            throw new ArgumentException("Customer must be at least 18 years old", nameof(birthDate));
    }

    #endregion
}
