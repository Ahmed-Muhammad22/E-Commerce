using Microsoft.AspNetCore.Mvc;
using Services.Abstraction.Contracts;
using Shared;
using Shared.Dtos;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [Route("api/[controller]")] 
    [ApiController]
    public class ProductsController(IServiceManager _serviceManager) : ControllerBase
    {
        //EndPoint ==> Get All Products
        [HttpGet] //BaseUrl/api/Products [Get]
        public async Task<ActionResult<PaginatedResult<ProductResultDto>>> GetAllProductsAsync([FromQuery]ProductSpecificationParameters parameters)
        => Ok(await _serviceManager.ProductService.GetAllProductsAsync(parameters));

        //EndPoint ==> Get All Brands
        [HttpGet("Brands")] //BaseUrl/api/Products/Brands [Get]
        public async Task<ActionResult<IEnumerable<BrandResultDto>>> GetAllBrandsAsync()
        => Ok(await _serviceManager.ProductService.GetAllBrandsAsync());

        //EndPoint ==> Get All Types
        [HttpGet("Types")] //BaseUrl/api/Products/Types [Get]
        public async Task<ActionResult<IEnumerable<TypeResultDto>>> GetAllTypesAsync()
            => Ok(await _serviceManager.ProductService.GetAllTypesAsync());

        //EndPoint ==> Get Product By Id
        [HttpGet("{id:int}")] //BaseUrl/api/Products/10 [HttpGet]
        public async Task<ActionResult<ProductResultDto>> GetProductById(int id)
        => Ok(await _serviceManager.ProductService.GetProductByIdAsync(id));



    }
}
