
using Desafio.Infra.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Desafio.Infra.Configure;


public class CustomerConfigure : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {

        builder.HasKey(c => c.Id);

        builder.HasIndex(c => c.Cpf).IsUnique();

        builder.HasIndex(c => c.Email).IsUnique();


    }
}