using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace ERP.Base
{
    public interface IRepository<TEntity> where TEntity: class
    {
        public DbContext Context { get; set; }
        TEntity Get<T>(T id);
        IEnumerable<TEntity> GetAll();
        IEnumerable<TEntity> Find(Expression<Func<TEntity, bool>> predicate);
        TEntity GetFirstEnitty();

        TEntity Add(TEntity entity);
        void AddRange(IEnumerable<TEntity> entities);

        bool Remove(TEntity entity);
        bool RemoveRange(IEnumerable<TEntity> entities);
        TEntity Update(TEntity uEntity);
        bool UpdateRange(IEnumerable<TEntity> entities);

        void ExcSql(List<SqlParameter> parameters, string sql);

        TEntity Generic_ExcSql_GetOne(List<SqlParameter> parameters, string sql);

        IEnumerable<TEntity> Generic_ExcSql_Many(List<SqlParameter> parameters, string sql);
    }
}
