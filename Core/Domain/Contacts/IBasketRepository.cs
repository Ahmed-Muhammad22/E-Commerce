using Domain.Entities.BasketModule;

namespace Domain.Contacts
{
    public interface IBasketRepository
    {
        //Get basket by id
        Task<CustomerBasket?> GetBasketAsync(string id);
        
        //Create or Update basket
        Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? timeToLive = null);

        //Delete basket
        Task<bool> DeleteBasketAsync(string id);
    }
}
