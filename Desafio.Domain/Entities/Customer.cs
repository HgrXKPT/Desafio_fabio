using System.Text.RegularExpressions;
using Desafio.SharedKernel.Base;

namespace Desafio.Domain.Entities;

public sealed class Customer : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public string Cpf { get; set; } = string.Empty;

    #region Constructs
    private Customer() { }

    private Customer(string name, string email, DateTime birthDate, string cpf)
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
        EmailValidate(email);
        BirthDateValidate(birthDate);
        CpfValidate(cpf);
        return new Customer(name, email, birthDate, cpf);
    }

    #endregion

    #region ValidateMethods

    private static void NameValidate(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentNullException(nameof(name), "Name cannot be empty");
        if (name.Length >= 255)
            throw new ArgumentException("Name cannot be longer than 255 characters", nameof(name));
    }

    private static void EmailValidate(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentNullException(nameof(email), "Email cannot be empty");

        var regex = new Regex(@"^[a-z0-9.]+@[a-z0-9]+\.[a-z]+\.?([a-z]+)?$");
        if (!regex.IsMatch(email))
            throw new ArgumentException("Invalid e-mail format", nameof(email));
    }

    private static void BirthDateValidate(DateTime birthDate)
    {
        if (birthDate == DateTime.MinValue)
            throw new ArgumentException("Birth date must be provided.", nameof(birthDate));
        if (birthDate > DateTime.Now)
            throw new ArgumentOutOfRangeException(nameof(birthDate), "Birth date cannot be in the future.");
        if (birthDate > DateTime.Today.AddYears(-18))
            throw new ArgumentException("Customer must be at least 18 years old", nameof(birthDate));
    }

    private static void CpfValidate(string cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
            throw new ArgumentNullException(nameof(cpf), "Cpf cannot be empty");
        if (cpf.Length != 11)
            throw new ArgumentException("Cpf must have exactly 11 digits", nameof(cpf));
        var regex = new Regex(@"^\d{11}$");
        if (!regex.IsMatch(cpf))
            throw new ArgumentException("Invalid cpf format", nameof(cpf));
    }

    #endregion
}
