using Domain.Entities.ProductModule;
using Shared;
using Shared.Enums;
using System.Linq.Expressions;

namespace Services.Specifications
{
    internal class ProductWithBrandAndTypeSpecifications : BaseSpecifications<Product, int>
    {
        //Get All Products ==> Include Types and Brands [Include]
        public ProductWithBrandAndTypeSpecifications(ProductSpecificationParameters parameters) :
            base(p =>(!parameters.TypeId.HasValue || p.TypeId == parameters.TypeId) && 
            (!parameters.BrandId.HasValue || p.BrandId == parameters.BrandId) &&
           (String.IsNullOrEmpty(parameters.Search) || p.Name.ToLower().Contains(parameters.Search.ToLower()))) 
        {

            AddIncludes(p => p.ProductBrand);
            AddIncludes(p => p.ProductType);
            //Switch 4 [Name Asc , Name Desc , Price Asc , Price Desc]
            switch (parameters.Sort)
            {
                case ProductSortingOptions.NameAsc:
                    AddOrderBy(p => p.Name);
                    break;
                case ProductSortingOptions.NameDesc:
                    AddOrderByDescending(p => p.Name);
                    break;
                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(p => p.Price);
                    break;
                case ProductSortingOptions.PriceDesc:
                    AddOrderByDescending(p => p.Price);
                    break;
                default:
                    break;
            }

            //Pagination
            ApplyPagination(parameters.PageSize, parameters.PageIndex);
        }
        //Get Product By Id ==> Included Types and Brands [Include] + Where [Criteria]
        public ProductWithBrandAndTypeSpecifications(int id) : base(p => p.Id == id)
        {
            AddIncludes(p => p.ProductBrand);
            AddIncludes(p => p.ProductType);
        }
    }
}
