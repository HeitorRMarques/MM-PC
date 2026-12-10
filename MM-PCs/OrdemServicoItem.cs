
using MM_PCs.Base;

namespace AssistenciaDomain
{
    public class OrdemServicoItem : BaseEntity
    {
        public int OrdemServicoId { get; set; }
        public OrdemServico? OrdemServico { get; set; }

        public int PecaId { get; set; }
        public Peca? Peca { get; set; }

        public int Quantidade { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal Subtotal => Quantidade * ValorUnitario;
    }
}