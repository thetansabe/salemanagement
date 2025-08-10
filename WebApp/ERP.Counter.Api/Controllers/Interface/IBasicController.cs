using System.Collections.Generic;

namespace ERP.Counter.Api
{
    public interface IBasicController<TEntity> where TEntity: class
    {
        public IEnumerable<TEntity> GetAll();
    }
}
