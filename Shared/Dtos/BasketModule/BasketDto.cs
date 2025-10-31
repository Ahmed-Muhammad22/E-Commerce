namespace Shared.Dtos.BasketModule
{
    public record BasketDto
    {
        public string Id { get; init; }= string.Empty;
        public ICollection<BasketItemDto> basketItems { get; init; } = [];
        public string? PaymentIntentId { get; init; }
        public string? ClientSecret { get; init; }
        public decimal? ShippingPrice { get; init; } // DeliveryMethod=> DeliveryMethod.price = ShippingPrice
        public int? DeliveryMethodId { get; init; }
    }
}
