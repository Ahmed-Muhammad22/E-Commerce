namespace Shared.Dtos.BasketModule
{
    public record BasketDto
    {
        public string Id { get; init; }
        public ICollection<BasketItemDto> basketItems { get; init; } = [];
    }
}
