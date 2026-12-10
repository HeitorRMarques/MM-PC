using MM_PCs.Base;

namespace AssistenciaRepository.Base
{
    public interface IBaseRepository<TEntity> where TEntity : class, IBaseEntity
    {
        void Inserir(TEntity obj);
        void Alterar(TEntity obj);
        void Excluir(int id);
        TEntity? Selecionar(int id);
        IList<TEntity> SelecionarTodos();
    }
}