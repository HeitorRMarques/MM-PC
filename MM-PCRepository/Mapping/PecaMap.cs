using AssistenciaDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AssistenciaRepository.Mapping
{
    public class PecaMap : IEntityTypeConfiguration<Peca>
    {
        public void Configure(EntityTypeBuilder<Peca> builder)
        {
            builder.ToTable("Pecas");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Descricao).IsRequired().HasMaxLength(120);
            builder.Property(x => x.PrecoUnitario).HasColumnType("decimal(10,2)");
            builder.Property(x => x.Estoque).IsRequired();
        }
    }
}