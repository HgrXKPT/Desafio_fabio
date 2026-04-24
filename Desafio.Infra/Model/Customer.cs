using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Desafio.Infra.Base;

namespace Desafio.Infra.Model;


[Table("Customers")]
public sealed class Customer : BaseEntity
{
    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Column("Birtdate")]
    public DateTime BirthDate { get; set; }

    [Required]
    [RegularExpression(@"^[a-z0-9.]+@[a-z0-9]+\.[a-z]+\.([a-z]+)?$")]
    [Length(11, 11)]
    public string Cpf { get; set; } = string.Empty;

    private Customer() { }

    private Customer(string name, string email, DateTime birthDate, string cpf)
    {
        Name = name;
        Email = email;
        BirthDate = birthDate;
        Cpf = cpf;

    }

    public static Customer NewCustomer(string name, string email, DateTime birthDate, string cpf)
    {
        return new Customer(name, email, birthDate, cpf);
    }
}