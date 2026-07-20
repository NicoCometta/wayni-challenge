using FilesManager.Domain.Entities;
using FilesManager.Domain.Persistance;

namespace FilesManager.Domain.Services
{
    public class BaseService<TEntity> : IService<TEntity>
        where TEntity : IEntityBase
    {
        protected readonly IUnitOfWork<ApplicationDbContext> UnitOfWork;

        public BaseService(IUnitOfWork<ApplicationDbContext> unitOfWork)
        {
            UnitOfWork = unitOfWork;
        }

        public void Create(TEntity entity)
        {
            if (entity is null)
            {
                throw new ArgumentNullException($"{nameof(entity)} is null. It's impossible to create the entity.");
            }
            UnitOfWork.Repository<TEntity>().Add(entity);
        }

        public void Delete(Guid id)
        {
            var entity = GetById(id);
            UnitOfWork.Repository<TEntity>().Delete(entity);
        }

        public TEntity GetById(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentNullException($"The Id is invalid. It's impossible to retrieve the entity.");
            }

            var entity = UnitOfWork.Repository<TEntity>().Get(id);
            if (entity is null)
            {
                throw new ArgumentNullException($"The entity with Id {id} does not exist. It's impossible to retrieve the entity.");
            }

            return entity;
        }

        public IEnumerable<TEntity> GetPaginated(int pageNumber, int pageSize)
        {
            if (pageNumber <= 0)
                throw new ArgumentOutOfRangeException($"The page number must be greater than zero. It's impossible to retrieve the entities.");

            if (pageSize <= 0)
                throw new ArgumentOutOfRangeException($"The page size must be greater than zero. It's impossible to retrieve the entities.");

            return UnitOfWork.Repository<TEntity>().GetAll().Skip((pageNumber - 1) * pageSize).Take(pageSize);
        }

        public void Update(TEntity entity)
        {
            if (entity is null)
            {
                throw new ArgumentNullException($"{nameof(entity)} is null. It's impossible to update the entity.");
            }
            UnitOfWork.Repository<TEntity>().Update(entity);
        }
    }
}
