
using MM_PCs.Base;

namespace AssistenciaDomain
{
    public class OrdemServico : BaseEntity
    {
        public DateTime DataAbertura { get; set; } = DateTime.Now;
        public string DefeitoRelatado { get; set; } = string.Empty;
        public string Status { get; set; } = "Aberta";
        public decimal ValorMaoDeObra { get; set; }

        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }

        public int EquipamentoId { get; set; }
        public Equipamento? Equipamento { get; set; }

        public ICollection<OrdemServicoItem> Itens { get; set; } = new List<OrdemServicoItem>();

        public decimal ValorTotal => ValorMaoDeObra + Itens.Sum(i => i.Subtotal);
    }
}