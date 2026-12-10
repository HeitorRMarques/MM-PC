
using FluentValidation;
using MM_PCs.Base;

namespace AssistenciaService.Base
{
    public interface IBaseService<TEntity> where TEntity : class, IBaseEntity
    {
        TEntity Inserir<TValidator>(TEntity obj) where TValidator : AbstractValidator<TEntity>;
        TEntity Alterar<TValidator>(TEntity obj) where TValidator : AbstractValidator<TEntity>;
        void Excluir(int id);
        TEntity? Selecionar(int id);
        IList<TEntity> SelecionarTodos();
    }
}