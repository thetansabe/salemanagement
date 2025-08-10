using ERP.DataModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace ERP.Counter.DataConnect
{
    public static class DbContextExtension
    {
        public static PropertyBuilder<TProperty> PropertyHasColumnNameTEntityId<TEntity, TProperty>(
            this EntityTypeBuilder<TEntity> entity, Expression<Func<TEntity, TProperty>> propertyEpression)
            where TEntity : class => entity.Property(propertyEpression).ValueGeneratedOnAdd();
        public static void CreateEntityBaseProperties<TEntity, TProperty>(
            this EntityTypeBuilder<TEntity> entity, Expression<Func<TEntity, TProperty>> idPropertyExtension) where TEntity : BaseDataModel<TProperty>
        {
            entity.PropertyHasColumnNameTEntityId(idPropertyExtension);

            entity.Property(e => e.CreatedDate)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getutcdate())");

            entity.Property(e => e.CreatedBy)
                .HasDefaultValue(1);

            entity.Property(e => e.ModifiedDate)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getutcdate())");

        }
        public static void ApplycationDefaultEntityTypeConfiguration(this ModelBuilder builder)
        {
            var configTypes = Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => !t.IsAbstract
                && !t.IsGenericTypeDefinition
                && t.GetTypeInfo()
                .ImplementedInterfaces
                .Any(i => i.GetTypeInfo().IsGenericType &&
                i.GetGenericTypeDefinition() == typeof(IEntityTypeConfiguration<>)));

            var entityMethod = typeof(ModelBuilder).GetMethods()
                .Single(x => x.Name == "Entity" &&
                x.IsGenericMethod &&
                x.ReturnType.IsGenericType &&
                x.ReturnType.GetGenericTypeDefinition() == typeof(EntityTypeBuilder<>));

            foreach (Type type in configTypes)
            {
                ConstructorInfo ctor = type.GetConstructors().First();
                var genericTypeArg = type.GetInterfaces().Single().GenericTypeArguments.Single();
                var genericMethod = entityMethod.MakeGenericMethod(genericTypeArg);
                var entityBuilder = genericMethod.Invoke(builder, null);
                var mapper = System.Runtime.Serialization.FormatterServices.GetUninitializedObject(type);
                mapper.GetType().GetMethod("Configure").Invoke(mapper, new[] { entityBuilder });

            }
        }
    }
}
