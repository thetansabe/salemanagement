using System.Collections.Generic;

namespace ERP.E00T.Api
{
    public interface IBasicController<TEntity> where TEntity: class
    {
        public IEnumerable<TEntity> GetAll();
    }
}
