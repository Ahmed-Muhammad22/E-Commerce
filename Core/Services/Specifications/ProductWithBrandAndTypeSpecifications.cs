using Domain.Entities.ProductModule;
using System.Linq.Expressions;

namespace Services.Specifications
{
    internal class ProductWithBrandAndTypeSpecifications : BaseSpecifications<Product, int>
    {
        //Get All Products ==> Include Types and Brands [Include]
        public ProductWithBrandAndTypeSpecifications(int? typeId, int? brandId) :
            base(p =>(!typeId.HasValue || p.TypeId == typeId) && 
            (!brandId.HasValue || p.BrandId == brandId))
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
