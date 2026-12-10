using AssistenciaDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AssistenciaRepository.Mapping
{
    public class OrdemServicoMap : IEntityTypeConfiguration<OrdemServico>
    {
        public void Configure(EntityTypeBuilder<OrdemServico> builder)
        {
            builder.ToTable("OrdensServico");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.DefeitoRelatado).IsRequired().HasMaxLength(300);
            builder.Property(x => x.Status).IsRequired().HasMaxLength(30);
            builder.Property(x => x.ValorMaoDeObra).HasColumnType("decimal(10,2)");

            builder.HasOne(x => x.Cliente)
                   .WithMany(c => c.OrdensServico)
                   .HasForeignKey(x => x.ClienteId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Equipamento)
                   .WithMany(e => e.OrdensServico)
                   .HasForeignKey(x => x.EquipamentoId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}