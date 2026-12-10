
using MM_PCs.Base;

namespace AssistenciaDomain
{
    public class Cliente : BaseEntity
    {
        public string Nome { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string CpfCnpj { get; set; } = string.Empty;
        public ICollection<OrdemServico> OrdensServico { get; set; } = new List<OrdemServico>();
    }
}


