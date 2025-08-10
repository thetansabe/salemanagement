using ERP.DataModel;
using System.Collections.Generic;

namespace ERP.Base
{
    public interface IService<TEntity> where TEntity : class
    {
        public List<TEntity> ToList(IEnumerable<TEntity> entitiesList);
        public IEnumerable<TEntity> sortByCreatedDate(IEnumerable<TEntity> iEntity, bool isIncrease);
        public TEntity FindById<T>(T id);
        public IEnumerable<TEntity> GetAll();
        public TEntity Create(TEntity iEntity);
        public IEnumerable<TEntity> Create(IEnumerable<TEntity> entitiesList);
        public bool Delete(TEntity iEntity);
        public bool Delete(IEnumerable<TEntity> entitiesList);
        public TEntity Update(TEntity iEntity);
        public bool Validate(TEntity iEntity);
    }
}
