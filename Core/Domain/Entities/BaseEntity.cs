namespace Domain.Entities
{
    public class BaseEntity<Tkey> //Generic class [BaseClass] specify the pk type
    {
        public Tkey Id { get; set; } //Id : Guid , id : string , id : int
    }
    
}
