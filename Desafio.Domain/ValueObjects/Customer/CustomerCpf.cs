using System.Text.RegularExpressions;

namespace Desafio.Domain.ValueObjects.Customer;

public class CustomerCpf
{
    public string Cpf { get; private set; } = string.Empty;

    #region Constructs

    private CustomerCpf(string cpf)
    {
        Cpf = cpf;
    }

    #endregion

    #region Factory Methods

    public static CustomerCpf NewCpf(string cpf)
    {
        CpfValidate(cpf);
        return new CustomerCpf(cpf);
    }

    #endregion

    #region Validate Methods

    private static void CpfValidate(string cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
            throw new ArgumentNullException(nameof(cpf), "Cpf cannot be empty");
        if (cpf.Length > 11)
            throw new ArgumentException(nameof(cpf), "Cpf must have 11 characters");
        var regex = new Regex(@"^\d{3}\.\d{3}\.\d{3}\-\d{2}$");
        bool isValid = regex.IsMatch(cpf);
        if (!isValid)
            throw new ArgumentException(nameof(cpf), "Invalid cpf format");
    }

    #endregion
}