using AssistenciaDomain;
using FluentValidation;

namespace AssistenciaService.Validators
{
    public class PecaValidator : AbstractValidator<Peca>
    {
        public PecaValidator()
        {
            RuleFor(x => x.Descricao).NotEmpty().WithMessage("A descrição da peça é obrigatória.");
            RuleFor(x => x.PrecoUnitario).GreaterThanOrEqualTo(0).WithMessage("O preço unitário não pode ser negativo.");
            RuleFor(x => x.Estoque).GreaterThanOrEqualTo(0).WithMessage("O estoque não pode ser negativo.");
        }
    }
}