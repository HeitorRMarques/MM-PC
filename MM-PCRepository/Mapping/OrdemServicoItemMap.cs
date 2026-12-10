using AssistenciaDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AssistenciaRepository.Mapping
{
    public class OrdemServicoItemMap : IEntityTypeConfiguration<OrdemServicoItem>
    {
        public void Configure(EntityTypeBuilder<OrdemServicoItem> builder)
        {
            builder.ToTable("OrdensServicoItens");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.ValorUnitario).HasColumnType("decimal(10,2)");

            builder.HasOne(x => x.OrdemServico)
                   .WithMany(o => o.Itens)
                   .HasForeignKey(x => x.OrdemServicoId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Peca)
                   .WithMany(p => p.ItensOrdem)
                   .HasForeignKey(x => x.PecaId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}