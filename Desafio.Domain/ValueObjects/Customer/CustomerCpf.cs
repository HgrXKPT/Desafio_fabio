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
            throw new ArgumentException("Cpf cannot be empty", nameof(cpf));
        if (cpf.Length != 11)
            throw new ArgumentException("Cpf must have exactly 11 digits", nameof(cpf));
        if (!Regex.IsMatch(cpf, @"^\d{11}$"))
            throw new ArgumentException("Cpf must contain only digits", nameof(cpf));
    }

    #endregion

    #region Implicit Operator

    public static implicit operator string(CustomerCpf cpf) => cpf.Cpf;

    #endregion
}
