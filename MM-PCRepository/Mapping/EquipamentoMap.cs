using AssistenciaDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AssistenciaRepository.Mapping
{
    public class EquipamentoMap : IEntityTypeConfiguration<Equipamento>
    {
        public void Configure(EntityTypeBuilder<Equipamento> builder)
        {
            builder.ToTable("Equipamentos");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Tipo).IsRequired().HasMaxLength(50);
            builder.Property(x => x.Marca).IsRequired().HasMaxLength(60);
            builder.Property(x => x.Modelo).IsRequired().HasMaxLength(80);
            builder.Property(x => x.NumeroSerie).HasMaxLength(80);
        }
    }

   
}