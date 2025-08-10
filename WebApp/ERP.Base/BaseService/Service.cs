using ERP.DataModel;
using System.Collections.Generic;
using System.Linq;

namespace ERP.Base
{
    public class Service<TEntity>:IService<TEntity> where TEntity: class
    {
        protected readonly IUnitOfWork<TEntity> UoW;
        public Service(IUnitOfWork<TEntity> iUoW)
        {
            UoW = iUoW;
        }
        public List<TEntity> ToList(IEnumerable<TEntity> entitiesList)
        {
            return (List<TEntity>)entitiesList;
        }
        public IEnumerable<TEntity> sortByCreatedDate( IEnumerable<TEntity> iEntity, bool isIncrease)
        {
            if(iEntity.First().GetType().BaseType is IBaseDataModel )
            {
                var temp = (IEnumerable<IBaseDataModel>)iEntity;
                var result =(IEnumerable<TEntity>) temp.OrderBy(entity => entity.CreatedDate);
                return result;
            }
            return iEntity;
        }
        public IEnumerable<TEntity> GetAll()
        {
            return UoW.EntityRepository<Repository<TEntity>>().GetAll();
        }
        public TEntity FindById<T>(T id)
        {
            return UoW.EntityRepository<Repository<TEntity>>().Get<T>(id);
        }
        public TEntity Create(TEntity iEntity)
        {
            return UoW.EntityRepository<Repository<TEntity>>().Add(iEntity);
        }
        public IEnumerable<TEntity> Create(IEnumerable<TEntity> entitiesList)
        {
            UoW.EntityRepository<Repository<TEntity>>().AddRange(entitiesList);
            return entitiesList;
        }
        public bool Delete(TEntity iEntity)
        {
            return UoW.EntityRepository<Repository<TEntity>>().Remove(iEntity);
        }
        public bool Delete(IEnumerable<TEntity> entitiesList)
        {
            UoW.EntityRepository<Repository<TEntity>>().RemoveRange(entitiesList);
            return true;
        }
        public TEntity Update(TEntity iEntity)
        {
            return UoW.EntityRepository<Repository<TEntity>>().Update(iEntity);
        }

        public virtual bool Validate(TEntity iEntity)
        {
            return true;
        }
    }
}
