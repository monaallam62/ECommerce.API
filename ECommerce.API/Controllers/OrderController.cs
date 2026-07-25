using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.OrdersDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    public class OrderController : ApiBaseController
    {
        private readonly IOrderService orderService;

        public OrderController(IOrderService orderService)
        {
            this.orderService = orderService;
        }
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<OrderToReturnDto>> CreateOrder(OrderDto orderDto , CancellationToken ct)
        {
            return ToActionResult(await orderService.CreateOrderAsync(orderDto,GetEmailFromToken(), ct));
        }
        [Authorize]
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<OrderToReturnDto>> GetOrderByIdAndEmailUserAsync(Guid id , CancellationToken ct)
        {
            return ToActionResult(await orderService.GetOrderByIdAndEmailUserAsync(id, GetEmailFromToken(), ct));
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<OrderToReturnDto>>> GetAllOrders(CancellationToken ct)
        {
            return ToActionResult(await orderService.GetAllOrderForSpecificUser(GetEmailFromToken(), ct));
        }

        [AllowAnonymous]
        [HttpGet("DeliveryMethod")]
        public async Task<ActionResult<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMethod(CancellationToken ct)
        {
            return ToActionResult(await orderService.GetDeliveryMethodAsync(ct));
        }
    }
}
