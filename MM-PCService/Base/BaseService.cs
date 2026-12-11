using AssistenciaRepository.Base;
using FluentValidation;
using MM_PCs.Base;
using System.ComponentModel.DataAnnotations;

namespace AssistenciaService.Base
{
    public class BaseService<TEntity> : IBaseService<TEntity> where TEntity : class, IBaseEntity
    {
        protected readonly IBaseRepository<TEntity> _repository;

        public BaseService(IBaseRepository<TEntity> repository)
        {
            _repository = repository;
        }

        public TEntity Inserir<TValidator>(TEntity obj) where TValidator : AbstractValidator<TEntity>
        {
            Validar(obj, Activator.CreateInstance<TValidator>());
            _repository.Inserir(obj);
            return obj;
        }

        public TEntity Alterar<TValidator>(TEntity obj) where TValidator : AbstractValidator<TEntity>
        {
            Validar(obj, Activator.CreateInstance<TValidator>());
            _repository.Alterar(obj);
            return obj;
        }

        public void Excluir(int id)
        {
            _repository.Excluir(id);
        }

        public TEntity? Selecionar(int id)
        {
            return _repository.Selecionar(id);
        }

        public IList<TEntity> SelecionarTodos()
        {
            return _repository.SelecionarTodos();
        }

        private static void Validar(TEntity obj, AbstractValidator<TEntity> validator)
        {
            var result = validator.Validate(obj);
            if (!result.IsValid)
            {
                var mensagens = string.Join(Environment.NewLine, result.Errors.Select(e => e.ErrorMessage));
                throw new FluentValidation.ValidationException(mensagens);
            }
        }
    }
}