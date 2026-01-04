using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Contracts.Specifications
{
    public class Specification<T, TResult>
    {
        public Expression<Func<T, bool>>? Criteria { get; private set; }
        public List<Expression<Func<T, object>>> Includes { get; } = new();
        public List<Func<IQueryable<T>, IIncludableQueryable<T, object>>> IncludeFuncs { get; } = new();
        public List<(Expression<Func<T, object>> KeySelector, bool Ascending)> OrderBys { get; } = new();
        public int? Skip { get; private set; }
        public int? Take { get; private set; }
        public bool IsPagingEnabled { get; private set; }
        public Expression<Func<T, TResult>>? Selector { get; private set; }
        public List<Filter> Filters { get; } = new();


        public void AddCriteria(Expression<Func<T, bool>> criteria) => Criteria = Criteria == null ? criteria : CombineExpressions(Criteria, criteria);
        public void AddInclude(Expression<Func<T, object>> includeExpression) => Includes.Add(includeExpression);
        public void AddInclude(Func<IQueryable<T>, IIncludableQueryable<T, object>> includeFunc) => IncludeFuncs.Add(includeFunc);
        public void AddOrderBy(Expression<Func<T, object>> keySelector, bool ascending = true) => OrderBys.Add((keySelector, ascending));
        public void ApplyPaging(int skip, int take) { Skip = skip; Take = take; IsPagingEnabled = true; }
        public void ApplySelector(Expression<Func<T, TResult>> selector) => Selector = selector;
        //public void AddFilter(string field, FilterOperator op, object? value) => Filters.Add((field, op, value));
        public void AddFilter(Filter filter) => Filters.Add(filter);
        //public void AddFilter(string field, FilterOperator op, object value) => Filters.Add(new Filter { Field = field, Operator = op, Value = value });

        private static Expression<Func<T, bool>> CombineExpressions(Expression<Func<T, bool>> first, Expression<Func<T, bool>> second)
        {
            var param = Expression.Parameter(typeof(T));
            var body = Expression.AndAlso(
                ReplaceParameter(first.Body, first.Parameters[0], param),
                ReplaceParameter(second.Body, second.Parameters[0], param)
            );
            return Expression.Lambda<Func<T, bool>>(body, param);
        }

        private static Expression ReplaceParameter(Expression expr, ParameterExpression toReplace, ParameterExpression replaceWith) =>
            new ParameterReplaceVisitor(toReplace, replaceWith).Visit(expr)!;

        private class ParameterReplaceVisitor : ExpressionVisitor
        {
            private readonly ParameterExpression _from, _to;
            public ParameterReplaceVisitor(ParameterExpression from, ParameterExpression to) { _from = from; _to = to; }
            protected override Expression VisitParameter(ParameterExpression node) => node == _from ? _to : base.VisitParameter(node);
        }
    
    }

    public class Filter
    {
        public string Field { get; set; } = string.Empty; // Can be "Name" or "UserRoleMasters.RoleName"
        public FilterOperator Operator { get; set; }
        public object Value { get; set; } = new object();
    }

}
