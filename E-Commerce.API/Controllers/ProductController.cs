using E_Commerce.API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")] //BaseUrl/api/Product
    [ApiController]
    public class ProductController : ControllerBase
    {
        [HttpGet("{id}")]  //BaseUrl/api/Product/100 [HttpGet]
        public ActionResult<Product> GetProduct(int id) { 
        
        return new Product() { Id = id } ;
        }

        [HttpGet("GetAllProducts")] //BaseUrl/api/Product/getAllProducts [HttpGet]
        public ActionResult<Product> GetAllProducts()
        {
            return new Product() { Id = 2025 };
        }
        [HttpPost("CreateProduct")]
        public ActionResult<Product> AddProduct(Product product)
        {
            return new Product() { Id = 2025 };
        }
        [HttpPut]
        public ActionResult<Product> UpdateProduct(Product product)
        {
            return new Product() { Id = 2023 };
        }
        [HttpDelete]
        public ActionResult<bool> DeleteProduct(int id)
        {
            return id > 20 ? true : false;
        }
    }
}
