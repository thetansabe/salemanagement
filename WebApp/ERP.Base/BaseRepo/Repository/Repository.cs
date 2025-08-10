using ERP.DataModel;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Base
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
    {
        public DbContext Context;
        protected DbSet<TEntity> dbSet;
        protected IDbContextTransaction manageDbTransaction;

        public Repository() { }
        public Repository(DbContext iContext)
        {
            this.Context = iContext;
            this.DbSet = iContext.Set<TEntity>();
        }

        DbContext IRepository<TEntity>.Context { 
            get { return Context; } 
            set { Context = value; } 
        }

        public DbSet<TEntity> DbSet { get => dbSet; set => dbSet = value; }

        public TEntity Add(TEntity entity) 
        {
            DbSet.Add(entity);
            Context.SaveChanges();
            return entity;
        }
        
        public void AddRange(IEnumerable<TEntity> entities)
        {
            DbSet.AddRange(entities);
            Context.SaveChanges();
        }
 
        public IEnumerable<TEntity> Find(Expression<Func<TEntity, bool>> predicate)
        {
            return DbSet.Where(predicate);
        }

        public TEntity Get<T>(T id)
        {
            return DbSet.Find(id);
        }

        public IEnumerable<TEntity> GetAll()
        {
            var result = DbSet.ToList();
            return result;
        }
        public TEntity GetFirstEnitty()
        {
            return DbSet.FirstOrDefault();
        }

        public bool Remove(TEntity entity)
        {
            DbSet.Remove(entity);
            Context.SaveChanges();
            return true;
        }

        public bool RemoveRange(IEnumerable<TEntity> entities)
        {
            DbSet.RemoveRange(entities);
            Context.SaveChanges();
            return true;
        }
        public TEntity Update(TEntity uEntity)
        {
            DbSet.Update(uEntity);
            Context.SaveChanges();
            return uEntity;
        }

        public bool UpdateRange(IEnumerable<TEntity> entities)
        {
            DbSet.UpdateRange(entities);
            Context.SaveChanges();
            return true;
        }

        public void ExcSql(List<SqlParameter> parameters, string sql)
        {
            dbSet.FromSqlRaw(sql, parameters.ToArray());
        }

        public TEntity Generic_ExcSql_GetOne(List<SqlParameter> parameters, string sql)
        {
            return dbSet
                .FromSqlRaw(sql, parameters.ToArray())
                .AsEnumerable()
                .FirstOrDefault();
        }

        public IEnumerable<TEntity> Generic_ExcSql_Many(List<SqlParameter> parameters, string sql)
        {
            return dbSet
                .FromSqlRaw(sql, parameters.ToArray())
                .ToList();
        }
    }
}
