using ECommerce.Application.Common;
using ECommerce.Application.DTOs.OrdersDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Contracts
{
    public interface IOrderService
    {
        //Create Order
        Task<Result<OrderToReturnDto>> CreateOrderAsync(OrderDto orderDto, string email, CancellationToken ct = default);
        Task<Result<IReadOnlyList<OrderToReturnDto>>> GetAllOrderForSpecificUser(string email , CancellationToken ct = default);
        Task<Result<OrderToReturnDto>> GetOrderByIdAndEmailUserAsync(Guid id , string email , CancellationToken ct = default);
        Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMethodAsync(CancellationToken ct = default);

    }
}
