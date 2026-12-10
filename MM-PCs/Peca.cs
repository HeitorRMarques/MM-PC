
using MM_PCs.Base;

namespace AssistenciaDomain
{
    public class Peca : BaseEntity
    {
        public string Descricao { get; set; } = string.Empty;
        public decimal PrecoUnitario { get; set; }
        public int Estoque { get; set; }
        public ICollection<OrdemServicoItem> ItensOrdem { get; set; } = new List<OrdemServicoItem>();
    }
}
