using Domain.Entities;

namespace Domain.Contacts
{
    public interface IUnitOfWork
    {
        //Complete , savechangeasync
        Task<int> SaveChangesAsync();
        //2) Method return obj from generic repo [Entity]
        //new GenericRepo<Product,int>
        //new GenericRepo<Order,Guid>
        //new GenericRepo<User,string>
        IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>;
    }
}
