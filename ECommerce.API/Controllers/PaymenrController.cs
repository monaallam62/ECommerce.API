using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.BasketDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    public class PaymenrController : ApiBaseController
    {
        private readonly IPaymentService paymentService;

        public PaymenrController(IPaymentService paymentService)
        {
            this.paymentService = paymentService;
        }
        [Authorize]
        [HttpPost("{basketId}")]
        public async Task<ActionResult<BasketDto>> CreateOrUpdatePaymentIntent(string basketId ,CancellationToken ct)
        {
            var result = await paymentService.CreateOrUpdatePaymentIntentAsync(basketId, ct);
            return ToActionResult(result);
        }
    }
}
