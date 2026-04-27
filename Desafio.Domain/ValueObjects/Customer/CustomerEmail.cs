using System;
using System.Text.RegularExpressions;

namespace Desafio.Domain.ValueObjects.Customer;

public class CustomerEmail
{
    public string Email { get; private set; } = string.Empty;

    #region Constructs

    private CustomerEmail(string email)
    {
        Email = email;
    }

    #endregion

    #region Factory Method

    public static CustomerEmail NewEmail(string email)
    {
        EmailValidate(email);
        return new CustomerEmail(email);
    }

    #endregion

    #region Validate Method

    private static void EmailValidate(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentNullException("Email cannot be empty");
        var regex = new Regex(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
        bool isValid = regex.IsMatch(email);
        if (!isValid)
            throw new ArgumentException(nameof(email), "Invalid e-mail format");
    }

    #endregion

    #region Implicit Operator

    public static implicit operator string(CustomerEmail email)
    {
        return email.Email;
    }

    #endregion

}