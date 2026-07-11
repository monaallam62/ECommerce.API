using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.BasketDtos;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    public class BasketController : ApiBaseController
    {
        private readonly IBasketService _basketService;  

        public BasketController(IBasketService basketService)
        {
            _basketService = basketService;
        }



        // GET :: BaseUrl/api/Basket/{id}

        [HttpGet("{id}")]
        public async Task<ActionResult<BasketDto>> GetBasket(string id, CancellationToken ct = default)
        {
            var result = await _basketService.GetBasketAsync(id, ct);
            return ToActionResult(result);
        }
        // POST :: BaseUrl/api/Basket => {Body}
        [HttpPost]
        public async Task<ActionResult<BasketDto>> CreateOrUpdateBasket(BasketDto basket, CancellationToken ct = default)
        {
            var result = await _basketService.CreateOrUpdateBasketAsync(basket,ct:ct);
            return ToActionResult(result);
        }

        // DELETE :: BaseUrl/api/Basket/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteBasket(string id, CancellationToken ct = default)
        {
            var result = await _basketService.DeleteBasketAsync(id, ct);
            return ToActionResult(result);
        }
    }
}
