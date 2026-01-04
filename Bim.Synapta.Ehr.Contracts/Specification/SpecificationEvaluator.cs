using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Bim.Synapta.Ehr.Contracts.Specifications
{
    public static class SpecificationEvaluator
    {
        public static IQueryable<TResult> GetQuery<T, TResult>(IQueryable<T> inputQuery, Specification<T, TResult> spec) where T : class
        {
            var query = inputQuery;
            if (spec.Criteria != null) query = query.Where(spec.Criteria);
            foreach (var f in spec.Filters)
            {
                var expr = BuildFilterExpression<T>(f);
                if (expr != null) query = query.Where(expr);
            }
            foreach (var include in spec.Includes) query = query.Include(include);
            foreach (var includeFunc in spec.IncludeFuncs) query = includeFunc(query);
            if (spec.OrderBys.Any())
            {
                IOrderedQueryable<T>? ordered = null;
                for (int i = 0; i < spec.OrderBys.Count; i++)
                {
                    var (keySelector, asc) = spec.OrderBys[i];
                    if (i == 0) ordered = asc ? query.OrderBy(keySelector) : query.OrderByDescending(keySelector);
                    else ordered = asc ? ordered!.ThenBy(keySelector) : ordered!.ThenByDescending(keySelector);
                }
                if (ordered != null) query = ordered;
            }
            if (spec.IsPagingEnabled) { if (spec.Skip.HasValue) query = query.Skip(spec.Skip.Value); if (spec.Take.HasValue) query = query.Take(spec.Take.Value); }
            if (spec.Selector != null) return query.Select(spec.Selector);
            if (typeof(TResult) == typeof(T)) return (IQueryable<TResult>)query;
            throw new InvalidOperationException("Selector required when TResult != T");
        }


        public static Expression<Func<T, bool>>? BuildFilterExpression<T>(Filter filter)
        {
            if (filter.Value == null) return null;

            ParameterExpression param = Expression.Parameter(typeof(T), "x");
            Expression? body=null;

            // Support nested properties using '.' (e.g., "UserRoleMasters.RoleName")
            string[] parts = filter.Field.Split('.');
            Expression property = param;
            Type type = typeof(T);

            foreach (var part in parts)
            {
                var propInfo = type.GetProperty(part) ?? throw new InvalidOperationException($"Property {part} not found on {type.Name}");
                property = Expression.Property(property, propInfo);
                type = propInfo.PropertyType;

                // If collection (ICollection<>), we will handle with Any() below
                if (type.IsGenericType && typeof(IEnumerable<>).IsAssignableFrom(type.GetGenericTypeDefinition()))
                {
                    Type elementType = type.GetGenericArguments()[0];
                    var lambdaParam = Expression.Parameter(elementType, "y");
                    var innerProp = Expression.Property(lambdaParam, part);
                    var innerValue = Expression.Constant(filter.Value);
                    var innerBody = filter.Operator switch
                    {
                        FilterOperator.Equals => (Expression)Expression.Equal(innerProp, Expression.Convert(innerValue, innerProp.Type)),
                        FilterOperator.Contains => (Expression)Expression.Call(innerProp, typeof(string).GetMethod("Contains", new[] { typeof(string) })!, innerValue),
                        _ => null
                    };
                    var anyLambda = Expression.Lambda(innerBody!, lambdaParam);
                    var anyCall = Expression.Call(typeof(Enumerable), "Any", new[] { elementType }, property, anyLambda);
                    body = anyCall;
                    break;
                }
            }

            if (body == null)
            {
                var constant = Expression.Constant(filter.Value);
                body = filter.Operator switch
                {
                    FilterOperator.Equals => Expression.Equal(property, Expression.Convert(constant, property.Type)),
                    FilterOperator.Contains => Expression.Call(property, typeof(string).GetMethod("Contains", new[] { typeof(string) })!, constant),
                    _ => null
                };
            }

            return body != null ? Expression.Lambda<Func<T, bool>>(body, param) : null;
        }
    }
}
