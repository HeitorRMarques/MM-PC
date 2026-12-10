using AssistenciaDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AssistenciaRepository.Mapping
{
    public class ClienteMap : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.ToTable("Clientes");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome).IsRequired().HasMaxLength(120);
            builder.Property(x => x.Telefone).HasMaxLength(20);
            builder.Property(x => x.Endereco).HasMaxLength(120);
            builder.Property(x => x.Bairro).HasMaxLength(120);
            builder.Property(x => x.CpfCnpj).HasMaxLength(20);
        }
    }

}