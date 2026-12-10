using AssistenciaDomain;
using FluentValidation;

namespace AssistenciaService.Validators
{
    public class EquipamentoValidator : AbstractValidator<Equipamento>
    {
        public EquipamentoValidator()
        {
            RuleFor(x => x.Tipo).NotEmpty().WithMessage("Informe o tipo do equipamento.");
            RuleFor(x => x.Marca).NotEmpty().WithMessage("Informe a marca do equipamento.");
            RuleFor(x => x.Modelo).NotEmpty().WithMessage("Informe o modelo do equipamento.");
        }
    }
}