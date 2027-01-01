using Shared;
using Shared.Dtos.ProductModule;
using Shared.Enums;
using System.Runtime.InteropServices;

namespace Services.Abstraction.Contracts
{
    public interface IProductService
    {
        //GetAllProducts
        Task<PaginatedResult<ProductResultDto>> GetAllProductsAsync(ProductSpecificationParameters parameters);
        //GetAllBrands
        Task<IEnumerable<BrandResultDto>> GetAllBrandsAsync();
        //GetAllTypes
        Task<IEnumerable<TypeResultDto>> GetAllTypesAsync();
        //GetProductById
        Task<ProductResultDto> GetProductByIdAsync(int id);
    }
}
