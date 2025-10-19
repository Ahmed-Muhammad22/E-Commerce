using Domain.Entities;
using System.Linq.Expressions;

namespace Domain.Contacts
{
    public interface ISpecifications<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        //Signature for property [Expression ==> Where ]
        public Expression<Func<TEntity, bool>>? Criteria { get; }

        //Signature for property [Expression ==> include]
        //Include(p => p.ProductType).Include(p => p.ProductBrand)
        public List<Expression<Func<TEntity, object>>> IncludeExpressions { get; }

    }
}
