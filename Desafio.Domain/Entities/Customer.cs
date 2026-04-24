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
            throw new ArgumentNullException(nameof(name), "Name cannot less than 255 characters");
    }
    private static void EmailValidate(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentNullException("Email cannot be empty");

        var regex = new Regex(@"^[a-z0-9.]+@[a-z0-9]+\.[a-z]+\.([a-z]+)?$");
        bool isValid = regex.IsMatch(email);
        if (!isValid)
            throw new ArgumentException(nameof(email), "Invalid e-mail format");
    }

    private static void BirthDateValidate(DateTime birthDate)
    {
        if (birthDate > DateTime.Now)
            throw new ArgumentOutOfRangeException(nameof(birthDate), "Birth date cannot be in the future.");
        if (birthDate == DateTime.MinValue)
            throw new ArgumentException(nameof(birthDate), "Birth date must be provided.");
        if (birthDate > DateTime.Today.AddYears(-18))
            throw new ArgumentException(nameof(birthDate), "Customer must be at least 18 years old");
    }

    private static void CpfValidate(string cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
            throw new ArgumentNullException(nameof(cpf), "Cpf cannot be empty");
        if (cpf.Length > 11)
            throw new ArgumentException(nameof(cpf), "Cpf must have 11 characters");
        var regex = new Regex(@"/^\d{3}\.\d{3}\.\d{3}\-\d{2}$/");
        bool isValid = regex.IsMatch(cpf);
        if (!isValid)
            throw new ArgumentException(nameof(isValid), "Invalid cpf format");

    }
    #endregion


}