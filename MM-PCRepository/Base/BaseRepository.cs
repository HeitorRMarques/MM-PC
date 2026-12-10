
using AssistenciaRepository.Context;
using Microsoft.EntityFrameworkCore;
using MM_PCRepository.Context;
using MM_PCs.Base;

namespace AssistenciaRepository.Base
{
    public class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : class, IBaseEntity
    {
        protected readonly MyDBContext _context;

        public BaseRepository(MyDBContext context)
        {
            _context = context;
        }

        public void Inserir(TEntity obj)
        {
            _context.Set<TEntity>().Add(obj);
            _context.SaveChanges();
        }

        public void Alterar(TEntity obj)
        {
            _context.Entry(obj).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void Excluir(int id)
        {
            var obj = Selecionar(id);
            if (obj != null)
            {
                _context.Set<TEntity>().Remove(obj);
                _context.SaveChanges();
            }
        }

        public TEntity? Selecionar(int id)
        {
            return _context.Set<TEntity>().Find(id);
        }

        public IList<TEntity> SelecionarTodos()
        {
            return _context.Set<TEntity>().AsNoTracking().ToList();
        }
    }
}