using Domain.Contacts;
using Domain.Entities;

namespace Presistence
{
    internal static class SpecificationEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(
            IQueryable<TEntity> inputQuery,
            ISpecifications<TEntity, TKey> specifications)
            where TEntity : BaseEntity<TKey>
        {
            var query = inputQuery;
            // Apply criteria
            if (specifications.Criteria != null)
                query = query.Where(specifications.Criteria);
            
            // Apply includes
            if (specifications.IncludeExpressions != null && specifications.IncludeExpressions.Count > 0)
            {
                //foreach (var expression in specifications.IncludeExpressions)
                //    query = query.Include(expression);
                query = specifications.IncludeExpressions
                        .Aggregate(query, (currentQuery, expression) => currentQuery.Include(expression));
            }
            return query;
        }
    }
}
