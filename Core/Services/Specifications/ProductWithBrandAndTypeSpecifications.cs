using Domain.Entities.ProductModule;
using System.Linq.Expressions;

namespace Services.Specifications
{
    internal class ProductWithBrandAndTypeSpecifications : BaseSpecifications<Product, int>
    {
        //Get All Products ==> Include Types and Brands [Include]
        public ProductWithBrandAndTypeSpecifications() : base(null)
        {

            AddIncludes(p => p.ProductBrand);
            AddIncludes(p => p.ProductType);
        }
        //Get Product By Id ==> Included Types and Brands [Include] + Where [Criteria]
        public ProductWithBrandAndTypeSpecifications(int id) : base(p => p.Id == id)
        {
            AddIncludes(p => p.ProductBrand);
            AddIncludes(p => p.ProductType);
        }
    }
}
