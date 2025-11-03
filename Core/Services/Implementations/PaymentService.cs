using AutoMapper;
using Domain.Contacts;
using Domain.Entities.BasketModule;
using Domain.Entities.OrderModule;
using Domain.Exceptions;
using Microsoft.Extensions.Configuration;
using Services.Abstraction.Contracts;
using Services.Specifications;
using Shared.Dtos.BasketModule;
using Stripe;
using Order = Domain.Entities.OrderModule.Order;

namespace Services.Implementations
{
    public class PaymentService(IConfiguration _configuration, IBasketRepository _basketRepository,
        IUnitOfWork _unitOfWork, IMapper _mapper) : IPaymentService
    {
        //public async Task<BasketDto> CreateOrUpdatePaymentIntentAsync(string basketId)
        //{
        //    //0- install stripe.net
        //    //1- set up key (secret key) ==> stripe key
        //    StripeConfiguration.ApiKey = _configuration.GetSection("StripeSettings")["SecretKey"];
        //    //2- get basket [by basketId] from basket repo
        //    var basket = await _basketRepository.GetBasketAsync(basketId)
        //        ?? throw new BasketNotFoundException(basketId);
        //    //3- validate items price ==> [basket.item.price == product.price] ==> product from db
        //    foreach (var item in basket.BasketItems)
        //    {
        //        var product = await _unitOfWork.GetRepository<Domain.Entities.ProductModule.Product, int>()
        //            .GetByIdAsync(item.Id)
        //            ?? throw new ProductNotFoundException(item.Id);
        //        item.Price = product.Price;
        //    }
        //    //4- validate shipping price ==> get delivery method [DeliveryMethodId] ==> shipping price = deliveryMethod.price
        //    if(! basket.DeliveryMethodId.HasValue) throw new Exception("No delivery method selected");
        //    var deliveryMethod = await _unitOfWork.GetRepository<Domain.Entities.OrderModule.DeliveryMethod, int>()
        //        .GetByIdAsync(basket.DeliveryMethodId.Value)
        //        ?? throw new DeliveryMethodNotFoundException(basket.DeliveryMethodId.Value);
        //    basket.ShippingPrice = deliveryMethod.Price;
        //    //5- total ==> [SubTotal + ShippingPrice] ==> cent ==> * 100 ==> Long
        //    //           ==>  (long) ([basket.items.q * basket.items.price] + shippingPrice [DeliveryMethod.Price]) * 100
        //    var amount = (long) (basket.BasketItems.Sum(i => i.Quantity * i.Price) + basket.ShippingPrice) * 100;
        //    //6- create or update paymentIntentId
        //    var stripeService = new PaymentIntentService();
        //    if (string.IsNullOrEmpty(basket.PaymentIntentId))
        //    {
        //        //create new paymentIntent
        //        var options = new PaymentIntentCreateOptions
        //        {
        //            Amount = amount,
        //            Currency = "USD",
        //            PaymentMethodTypes = ["card"]
        //        };
        //        var paymentIntent = await stripeService.CreateAsync(options);
        //        basket.PaymentIntentId = paymentIntent.Id;
        //        basket.ClientSecret = paymentIntent.ClientSecret;
        //    }
        //    else
        //    {
        //        //1- product in db price changed ==> [Db ==> 100 ==> 200]
        //        //2- user + - Quantity
        //        //3- user change delivery method 
        //        //4- Admin db ==> change delivery method price

        //        //update existing paymentIntent
        //        var options = new PaymentIntentUpdateOptions
        //        {
        //            Amount = amount //new amount
        //        };
        //        await stripeService.UpdateAsync(basket.PaymentIntentId, options);
        //    }

        //    //7- save changes [Update] Basket
        //    await _basketRepository.CreateOrUpdateBasketAsync(basket);
        //    //8- Map  to BasketDto ==> return
        //    return _mapper.Map<BasketDto>(basket);

        //}

        public async Task<BasketDto> CreateOrUpdatePaymentIntentAsync(string basketId)
        {
            StripeConfiguration.ApiKey = _configuration.GetSection("StripeSettings")["SecretKey"];
            var basket = await GetBasketAsync(basketId);
            await ValidateBasketAsync(basket);
            var amount = CalculateTotalAsync(basket);
            await CreationOrUpdatePaymentIntentAsync(basket, amount);
            await _basketRepository.CreateOrUpdateBasketAsync(basket);
            return _mapper.Map<BasketDto>(basket);
        }

        private async Task CreationOrUpdatePaymentIntentAsync(CustomerBasket basket, long amount)
        {
            var stripeService = new PaymentIntentService();
            if (string.IsNullOrEmpty(basket.PaymentIntentId))
            {
                //create new paymentIntent
                var options = new PaymentIntentCreateOptions()
                {
                    Amount = amount,
                    Currency = "USD",
                    PaymentMethodTypes = ["card"]
                };
                var paymentIntent = await stripeService.CreateAsync(options);
                basket.PaymentIntentId = paymentIntent.Id;
                basket.ClientSecret = paymentIntent.ClientSecret;
            }
            else
            {
                //1- product in db price changed ==> [Db ==> 100 ==> 200]
                //2- user + - Quantity
                //3- user change delivery method 
                //4- Admin db ==> change delivery method price

                //update existing paymentIntent
                var options = new PaymentIntentUpdateOptions()
                {
                    Amount = amount //new amount
                };
                await stripeService.UpdateAsync(basket.PaymentIntentId, options);
            }
        }

        private long CalculateTotalAsync(CustomerBasket basket)
        {
            var amount = (long)(basket.Items.Sum(i => i.Quantity * i.Price) + basket.ShippingPrice) * 100;
            return amount;
        }

        private async Task<CustomerBasket> GetBasketAsync(string basketId)
        {
             return await _basketRepository.GetBasketAsync(basketId)
                ?? throw new BasketNotFoundException(basketId);
           
        }
        private async Task ValidateBasketAsync(CustomerBasket basket)
        {
            foreach (var item in basket.Items)
            {
                var product = await _unitOfWork.GetRepository<Domain.Entities.ProductModule.Product, int>()
                    .GetByIdAsync(item.Id)
                    ?? throw new ProductNotFoundException(item.Id);
                item.Price = product.Price;
            }
            if (!basket.DeliveryMethodId.HasValue) throw new Exception("No delivery method selected");
            var deliveryMethod = await _unitOfWork.GetRepository<Domain.Entities.OrderModule.DeliveryMethod, int>()
                .GetByIdAsync(basket.DeliveryMethodId.Value)
                ?? throw new DeliveryMethodNotFoundException(basket.DeliveryMethodId.Value);
            basket.ShippingPrice = deliveryMethod.Price;
        }

        public async Task UpdatePaymentStatusAsync(string json, string signatureHeader)
        {
            string endpointSecret = _configuration.GetSection("StripeSettings")["EndPointSecret"];

            var stripeEvent = EventUtility.ParseEvent(json, throwOnApiVersionMismatch:false);

            stripeEvent = EventUtility.ConstructEvent(json, signatureHeader, endpointSecret, throwOnApiVersionMismatch: false);
            var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
           
            if (stripeEvent.Type == EventTypes.PaymentIntentSucceeded)
            {
                //Change order payment status to PaymentReceived
                await UpdatePaymentStatusReceivedAsync(paymentIntent.Id);
            }
            else if (stripeEvent.Type == EventTypes.PaymentIntentPaymentFailed)
            {
                //Change order payment status to PaymentFailed
                await UpdatePaymentStatusFailedAsync(paymentIntent.Id);
            }
            else
            {
                // Unexpected event type
                Console.WriteLine("Unhandled event type: {0}", stripeEvent.Type);
            }

          
        }

        private async Task UpdatePaymentStatusFailedAsync(string paymentIntentId)
        {
            var orderRepo = _unitOfWork.GetRepository<Order, Guid>();
            var order = await orderRepo.GetByIdAsync
                (new OrderWithPaymentIntentIdSpecifications(paymentIntentId));
            if (order is not null)
            {
                order.PaymentStatus = OrderPaymentStatus.PaymentFailed;
                orderRepo.Update(order);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        private async Task UpdatePaymentStatusReceivedAsync(string paymentIntentId)
        {
            var orderRepo = _unitOfWork.GetRepository<Order, Guid>();
            var order = await orderRepo.GetByIdAsync
                (new OrderWithPaymentIntentIdSpecifications(paymentIntentId));
            if (order is not null)
            {
                order.PaymentStatus = OrderPaymentStatus.PaymentReceived;
                orderRepo.Update(order);
                await _unitOfWork.SaveChangesAsync();
            }
        }
    }
}
