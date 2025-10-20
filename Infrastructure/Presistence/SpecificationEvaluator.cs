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
            
            if (specifications.OrderBy != null)
                query = query.OrderBy(specifications.OrderBy);
            if (specifications.OrderByDescending != null)
                query = query.OrderByDescending(specifications.OrderByDescending);

            // Apply includes
            if (specifications.IncludeExpressions != null && specifications.IncludeExpressions.Count > 0)
            {
                //foreach (var expression in specifications.IncludeExpressions)
                //    query = query.Include(expression);
                //dbContext.Products.Where(p=> p.Id==10).Include(p => p.ProductBrand)
                //dbContext.Products.Where(p=> p.Id==10).Include(p => p.ProductBrand).Include(p => p.ProductType)
                query = specifications.IncludeExpressions
                        .Aggregate(query, (currentQuery, expression) => currentQuery.Include(expression));
            }

            // Apply pagination
            if (specifications.IsPaginated)
                query = query.Skip(specifications.Skip).Take(specifications.Take);

            return query;
        }
    }
}
