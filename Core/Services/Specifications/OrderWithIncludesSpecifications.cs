using Domain.Entities.OrderModule;

namespace Services.Specifications
{
    internal class OrderWithIncludesSpecifications : BaseSpecifications<Order, Guid>
    {
        //Get order by id ==> criteria ==> id ==> o.id, includes orderItems , DeliveryMethod
        public OrderWithIncludesSpecifications(Guid id) : base(o => o.Id == id)
        {
            AddIncludes(o => o.orderItems);
            AddIncludes(o => o.DeliveryMethod);
        }
        //Get order by userEmail ==> criteria ==> Email ==> o.Email, includes orderItems , DeliveryMethod
        public OrderWithIncludesSpecifications(string userEmail) : base(o => o.UserEmail == userEmail)
        {
            AddIncludes(o => o.orderItems);
            AddIncludes(o => o.DeliveryMethod);
            AddIncludes(o => o.OrderDate);
        }
    }
 }
