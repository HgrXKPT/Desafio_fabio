using Desafio.Domain.Entities;
using Desafio.Domain.ValueObjects.Customer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Desafio.Infra.Persistence.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(c => c.BirthDate).IsRequired();

        builder.Property(c => c.Email)
            .HasConversion(
                v => v.Email,
                v => CustomerEmail.NewEmail(v))
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(c => c.Cpf)
            .HasConversion(
                v => v.Cpf,
                v => CustomerCpf.NewCpf(v))
            .IsRequired()
            .HasMaxLength(11);

        builder.HasIndex(c => c.Cpf).IsUnique();
        builder.HasIndex(c => c.Email).IsUnique();
    }
}
