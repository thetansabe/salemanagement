using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using ERP.DataModel;
using Microsoft.Extensions.Configuration;
using System.IO;
using Microsoft.Data.SqlClient;

namespace ERP.Counter.DataConnect
{
    public partial class CounterContext : DbContext
    {
        public CounterContext()
            : base()
        {

        }
        public CounterContext(DbContextOptions<CounterContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //base.OnConfiguring(optionsBuilder);
            //optionsBuilder.UseSqlServer(
            //    "Server=LAPTOP-HGVFLFOQ;Database=ProductAndPriceTable;Trusted_Connection=True;Encrypt=False",
            //    d => { d.MigrationsHistoryTable("__EFMigrationsHistory", "Counter"); }
            //);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.ApplycationDefaultEntityTypeConfiguration();

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                entityType.SetTableName(entityType.GetTableName());
            }
        }
        public override int SaveChanges()
        {
            var now = DateTime.UtcNow;
            foreach (var changeEntity in ChangeTracker.Entries())
            {
                if (changeEntity.Entity is IBaseDataModel entity)
                {
                    switch (changeEntity.State)
                    {
                        case EntityState.Added:
                            entity.CreatedDate = now;
                            break;

                        case EntityState.Modified:
                            entity.ModifiedDate = now;
                            break;
                    }
                }
            }
            return base.SaveChanges();
        }
    }
}
