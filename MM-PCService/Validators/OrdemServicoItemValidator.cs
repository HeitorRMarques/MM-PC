using AssistenciaDomain;
using FluentValidation;

namespace AssistenciaService.Validators
{
    public class OrdemServicoItemValidator : AbstractValidator<OrdemServicoItem>
    {
        public OrdemServicoItemValidator()
        {
            RuleFor(x => x.PecaId).GreaterThan(0).WithMessage("Selecione uma peça.");
            RuleFor(x => x.Quantidade).GreaterThan(0).WithMessage("A quantidade deve ser maior que zero.");
            RuleFor(x => x.ValorUnitario).GreaterThanOrEqualTo(0).WithMessage("O valor unitário não pode ser negativo.");
        }
    }
}