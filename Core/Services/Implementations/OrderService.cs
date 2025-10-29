using AutoMapper;
using Domain.Contacts;
using Domain.Entities.BasketModule;
using Domain.Entities.OrderModule;
using Domain.Entities.ProductModule;
using Domain.Exceptions;
using Services.Abstraction.Contracts;
using Shared.Dtos.OrderModule;

namespace Services.Implementations
{
    internal class OrderService(IMapper _mapper, IBasketRepository _basketRepository,
        IUnitOfWork _unitOfWork) : IOrderService
    {
        public async Task<OrderResult> CreateOrderAsync(OrderRequest orderRequest, string userEmail)
        {
            //1-Mapping address dto to address 
            var address = _mapper.Map<Address>(orderRequest.ShippingAddress);
            //2-GetOrderItems ==> BasketId ==> Basket ==> BasketItems [Id]
            var basket = await _basketRepository.GetBasketAsync(orderRequest.BasketId)
                ?? throw new BasketNotFoundException(orderRequest.BasketId);
            var orderItems = new List<OrderItem>();
            foreach (var item in basket.BasketItems)
            {
               var product = await _unitOfWork.GetRepository<Product, int>()
                    .GetByIdAsync(item.Id) ?? throw new ProductNotFoundException(item.Id);
                orderItems.Add(CreateOrderItem(product,item));
            }

            //3-GetDeliveryMethod ==> DeliveryMethodId ==> DB
            var deliveryMethod = await _unitOfWork.GetRepository<DeliveryMethod, int>()
                .GetByIdAsync(orderRequest.DeliveryMethodId)
                ?? throw new DeliveryMethodNotFoundException(orderRequest.DeliveryMethodId);
            //4-Calculate SubTotal ==> OrderItems==> OrderItem.Price * OrderItem.Quantity
            var subTotal = orderItems.Sum(o => o.Price * o.Quantity);
            //5-Create obj from order ==> params , Add DB , SaveChanges
            var orderToCreate = new Order(userEmail, address, orderItems, deliveryMethod, subTotal);
            await _unitOfWork.GetRepository<Order, Guid>().AddAsync(orderToCreate);
            await _unitOfWork.SaveChangesAsync();
            //6-Mapping order to OrderResult
            return _mapper.Map<OrderResult>(orderToCreate);

        }

        private OrderItem CreateOrderItem(Product product, BasketItem item)
        {
            var productInOrderItem = new ProductInOrderItem(product.Id, product.Name, product.PictureUrl);
            return new OrderItem( productInOrderItem, product.Price,item.Quantity);



        }

        public Task<IEnumerable<DeliveryMethodResult>> GetDeliveryMethodsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<OrderResult> GetOrderByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<OrderResult>> GetOrdersByEmailAsync(string userEmail)
        {
            throw new NotImplementedException();
        }
    }
}
