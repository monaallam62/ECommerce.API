using ECommerce.Application.Common;
using ECommerce.Application.DTOs.BasketDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Contracts
{
    public interface IBasketService
    {
        // Get basket by ID
        Task<Result<BasketDto>> GetBasketAsync(string basketId, CancellationToken ct = default);

        // Create or update basket with optional TTL (Time-To-Live)
        Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket, TimeSpan? TLV = default, CancellationToken ct = default);

        // Delete basket by ID
        Task<Result<bool>> DeleteBasketAsync(string basketId, CancellationToken ct = default);
    }
}
