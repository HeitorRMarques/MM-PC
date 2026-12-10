using AssistenciaDomain;
using FluentValidation;

namespace AssistenciaService.Validators
{
    public class OrdemServicoValidator : AbstractValidator<OrdemServico>
    {
        public OrdemServicoValidator()
        {
            RuleFor(x => x.ClienteId).GreaterThan(0).WithMessage("Selecione um cliente.");
            RuleFor(x => x.EquipamentoId).GreaterThan(0).WithMessage("Selecione um equipamento.");
            RuleFor(x => x.DefeitoRelatado).NotEmpty().WithMessage("Descreva o defeito relatado.");
            RuleFor(x => x.ValorMaoDeObra).GreaterThanOrEqualTo(0).WithMessage("O valor de mão de obra não pode ser negativo.");
        }
    }
}