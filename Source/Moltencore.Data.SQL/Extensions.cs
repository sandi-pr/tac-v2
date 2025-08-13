using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.EntityFrameworkCore.Storage;
using MoltenCore.Data.SQL.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;

namespace MoltenCore.Data.SQL
{
    public static class Extensions
    {
        public static string ToSql<TEntity>(this IQueryable<TEntity> query) where TEntity : class
        {
            var enumerator = query.Provider.Execute<IEnumerable<TEntity>>(query.Expression).GetEnumerator();
            var relationalCommandCache = enumerator.Private("_relationalCommandCache");
            var selectExpression = relationalCommandCache.Private<SelectExpression>("_selectExpression");
            var factory = relationalCommandCache.Private<IQuerySqlGeneratorFactory>("_querySqlGeneratorFactory");

            var sqlGenerator = factory.Create();
            var command = sqlGenerator.GetCommand(selectExpression);

            string sql = command.CommandText;
            return sql;
        }

        public static IQueryable<BaseEntity> CastReflected(this IQueryable<BaseEntity> set, Type type)
        {
            var cast = typeof(Queryable).GetMethod("Cast");
            var cast2 = cast.MakeGenericMethod(type);
            var fnl = cast2.Invoke(null, new object[] { set }) as IQueryable<BaseEntity>;
            return fnl;
        }

        public static IQueryable<object> CastReflected<T>(this IQueryable<T> set, Type type)
        {
            var cast = typeof(Queryable).GetMethod("Cast");
            var cast2 = cast.MakeGenericMethod(type);
            var fnl = cast2.Invoke(null, new object[] { set }) as IQueryable<BaseEntity>;
            if(fnl == null)
            {
                var fnl2 = cast2.Invoke(null, new object[] { set }) as IQueryable<object>;
                return fnl2 ?? set.Cast<object>();
            }
            return fnl?? set.Cast<object>();
        }

        public static T GetProperty<T>(this BaseEntity entity, string name)
        {
            return (T)entity.GetType().GetProperty(name).GetValue(entity);
        }

        public static IQueryable<T> UseIndex<T>(this  DbSet<BaseEntity> set, BaseDB data, string indexName) where T : BaseEntity
        {
            Type typeParameterType = typeof(T);
            return set.FromSqlRaw("SELECT * FROM `" + data.Model.FindEntityType(typeParameterType).GetTableName() + "` USE INDEX (" + indexName + ")").Cast<T>();
        }

        private static object Private(this object obj, string privateField) => obj?.GetType().GetField(privateField, BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(obj);
        private static T Private<T>(this object obj, string privateField) => (T)obj?.GetType().GetField(privateField, BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(obj);

        public static IQueryable CastToGenericIQueryable(this IQueryable source, Type genericType)
        {
            var castMethod = typeof(Queryable).GetMethod(nameof(Queryable.Cast)).MakeGenericMethod(genericType);
            return (IQueryable)castMethod.Invoke(null, new object[] { source });
        }

        public static IQueryable DynamicInclude(this IQueryable source, string navigationPropertyPath)
        {
            if (source == null || source.ElementType == null) // Perbaikan kecil untuk penanganan null
            {
                return source;
            }

            var entityType = source.ElementType;

            // Dapatkan PropertyInfo untuk navigationPropertyPath
            var propertyInfo = entityType.GetProperty(navigationPropertyPath);
            if (propertyInfo == null) // Tidak perlu memeriksa IsAssignableFrom(BaseEntity) di sini, biarkan .Include() yang validasi relasinya
            {
                // Jika properti tidak ditemukan, kembali saja source tanpa include.
                return source;
            }

            // Buat ekspresi lambda: e => e.NavigationProperty
            var param = Expression.Parameter(entityType, "e");
            var propertyAccess = Expression.Property(param, propertyInfo);
            var lambda = Expression.Lambda(propertyAccess, param);

            // Temukan metode Include generik yang tepat
            var includeMethod = typeof(EntityFrameworkQueryableExtensions).GetMethods()
                .Where(m => m.Name == nameof(EntityFrameworkQueryableExtensions.Include) && m.IsGenericMethodDefinition)
                .Select(m => m.MakeGenericMethod(entityType, propertyInfo.PropertyType))
                .FirstOrDefault();

            if (includeMethod == null)
            {
                // Ini seharusnya tidak terjadi jika EF Core direferensikan dengan benar
                // dan propertiInfo.PropertyType valid
                return source;
            }

            // Panggil metode Include
            return (IQueryable)includeMethod.Invoke(null, new object[] { source, lambda });
        }
    }

    public static class ExpressionExtensions
    {
        public static Expression<Func<TTarget, bool>> Convert<TSource, TTarget>( this Expression<Func<TSource, bool>> root)
        {
            var visitor = new ParameterTypeVisitor<TSource, TTarget>();
            return (Expression<Func<TTarget, bool>>)visitor.Visit(root);
        }

        class ParameterTypeVisitor<TSource, TTarget> : ExpressionVisitor
        {
            private ReadOnlyCollection<ParameterExpression> _parameters;

            protected override Expression VisitParameter(ParameterExpression node)
            {
                return _parameters?.FirstOrDefault(p => p.Name == node.Name)
                  ?? (node.Type == typeof(TSource) ? Expression.Parameter(typeof(TTarget), node.Name) : node);
            }

            protected override Expression VisitLambda<T>(Expression<T> node)
            {
                _parameters = VisitAndConvert<ParameterExpression>(node.Parameters, "VisitLambda");
                return Expression.Lambda(Visit(node.Body), _parameters);
            }
        }
    }

    public static class ModelBuilderExtensions
    {

        static void SetQueryFilter<TEntity, TEntityInterface>(
          this ModelBuilder builder,
          Expression<Func<TEntityInterface, bool>> filterExpression)
            where TEntityInterface : class
            where TEntity : class, TEntityInterface
        {
            var concreteExpression = filterExpression
              .Convert<TEntityInterface, TEntity>();
            builder.Entity<TEntity>()
              .HasQueryFilter(concreteExpression);
        }

        static readonly MethodInfo SetQueryFilterMethod = typeof(ModelBuilderExtensions).GetMethods(BindingFlags.NonPublic | BindingFlags.Static).Single(t => t.IsGenericMethod && t.Name == nameof(SetQueryFilter));

        public static void SetEntityQueryFilter<TEntityInterface>(this ModelBuilder builder, Type entityType, Expression<Func<TEntityInterface, bool>> filterExpression)
        {
            SetQueryFilterMethod
              .MakeGenericMethod(entityType, typeof(TEntityInterface))
              .Invoke(null, new object[] { builder, filterExpression });
        }
    }

}
