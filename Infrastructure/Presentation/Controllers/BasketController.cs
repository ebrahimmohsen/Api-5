using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.SignalR.Management;
using ServiceAbstraction;
using Shared.DataTransferObjects.BasketModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BasketController(ServiceAbstraction.IServiceManager _serviceManager) : ControllerBase
    {
        //Get Basket
        [HttpGet] //Get: baseurl/api/basket
        public async Task<IActionResult> GetBasket(string key)
        {
            var basket = await _serviceManager.BasketService.GetBasketAsync(key);
            return Ok(basket);
        }

        //Create Or Update Basket
        [HttpPost] //Post: baseurl/api/basket
        public async Task<IActionResult> CreateOrUpdateBasket(BasketDto basket)
        {
            var Basket = await _serviceManager.BasketService.CreateOrUpdateBasketAsync(basket);
            return Ok(Basket);
        }

        //Delete Basket
        [HttpDelete("{Key}")] //Delete: baseurl/api/basket/baket01
        public async Task< ActionResult <bool>> DeleteBasket(string key)
        {
            var result = await _serviceManager.BasketService.DeleteBasketAsync(key);
            return Ok(result);
        }
    }
}
