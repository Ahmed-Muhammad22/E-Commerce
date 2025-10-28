namespace Shared.Dtos.OrderModule
{
    public record OrderResult
    {
        public Guid Id { get; init; }
        public string UserEmail { get; init; } = string.Empty;
        public AddressDto ShippingAddress { get; init; }
        public ICollection<OrderItemDto> orderItems { get; init; } = new List<OrderItemDto>();
        public string PaymentStatus { get; init; } = string.Empty ;
        public string DeliveryMethod { get; init; }
        public int? DeliveryMethodId { get; init; }
        public decimal SubTotal { get; init; } //SubTotal = OrderItem1.Q * OrderItem1*price + OrderItem2.Q * OrderItem2*price
        public decimal Total { get; init; } //SubTotal + DeliveryMethod.Price
        public DateTimeOffset OrderDate { get; init; } = DateTimeOffset.UtcNow;
        public string PaymentIntentId { get; init; } = string.Empty;
    }
}
