using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Abstraction.Contracts;
using Shared.Dtos.BasketModule;

namespace Presentation.Controllers
{
    [Authorize]
    public class BasketController(IServiceManager _serviceManager): ApiController
    {
        //Get BaseUrl/api/Basket?id=Basket01
        [HttpGet]
        public async Task<ActionResult<BasketDto>> GetBasketAsync(string id)
        => await _serviceManager.BasketService.GetBasketAsync(id);

        //Post  BaseUrl/api/Basket
        [HttpPost]
        public async Task<ActionResult<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket)
        => await _serviceManager.BasketService.CreateOrUpdateBasketAsync(basket);

        //Delete BaseUrl/api/Basket/Basket01
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteBasketAsync(string id)
        {
            await _serviceManager.BasketService.DeleteBasketAsync(id);
            return NoContent();//204
        }
     

    }
}
