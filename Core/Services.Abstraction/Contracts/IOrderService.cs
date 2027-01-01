using Shared.Dtos.OrderModule;

namespace Services.Abstraction.Contracts
{
    public interface IOrderService
    {
        //GetById ==> Take Guid Id ==> Return Order result
        Task<OrderResult> GetOrderByIdAsync(Guid id);
        //GetAllByEmail ==> Take string Email ==> Return IEnumerable <OrderResult>
        Task<IEnumerable<OrderResult>> GetOrdersByEmailAsync(string userEmail);
        //CreateOrder ==> Take OrderRequest , string Email ==> Return Order result
        Task<OrderResult> CreateOrderAsync(OrderRequest order, string userEmail);
        //GetDeliveryMethods ==> Return IEnumerable <DeliveryMethodResult>
        Task<IEnumerable<DeliveryMethodResult>> GetDeliveryMethodsAsync();
    }
}
