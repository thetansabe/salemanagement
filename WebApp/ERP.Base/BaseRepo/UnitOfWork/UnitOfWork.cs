using Microsoft.EntityFrameworkCore;
using System;

namespace ERP.Base
{
    public class UnitOfWork<TEntity> : IUnitOfWork<TEntity> where TEntity : class
    {
        public DbContext context { get; set; }

        private Repository<TEntity> entityRepository;
        private bool disposed = false;
        public UnitOfWork(DbContext iDBContext)
        {
            context = iDBContext;
        }

        public IRepository<TEntity> EntityRepository<RepoType>() where RepoType : IRepository<TEntity>, new()
        {
            IRepository<TEntity> repo = new RepoType();
            
            repo.Context = context;
            Repository<TEntity> temp = (Repository<TEntity>)repo;
            temp.DbSet = context.Set<TEntity>();
            
            
            return temp;
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    context.Dispose();
                }
            }
            this.disposed = true;
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        public DbContext GetContext()
        {
            return this.context;
        }
        public bool RollBack()
        {
            context.Database.RollbackTransaction();
            return true;
        }
    }
}
