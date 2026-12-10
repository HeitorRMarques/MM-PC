
using MM_PCs.Base;

namespace AssistenciaDomain
{
    public class Equipamento : BaseEntity
    {
        public string Tipo { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string NumeroSerie { get; set; } = string.Empty;
        public ICollection<OrdemServico> OrdensServico { get; set; } = new List<OrdemServico>();
    }
}
