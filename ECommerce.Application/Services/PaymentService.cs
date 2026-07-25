using AutoMapper;
using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.BasketDtos;
using ECommerce.Application.Specification;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Orders;
using ECommerce.Domain.Entities.Products;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IBasketRepository basketRepository;
        private readonly IUnitOfWork unitOfWork;
        private readonly IPaymentGatway paymentGatway;
        private readonly IMapper mapper;
        private readonly PaymentGatwaySettings paymentGatwaySettings;

        public PaymentService(IBasketRepository basketRepository , IUnitOfWork unitOfWork , IPaymentGatway paymentGatway , IMapper mapper, IOptions<PaymentGatwaySettings> options)
        {
            this.basketRepository = basketRepository;
            this.unitOfWork = unitOfWork;
            this.paymentGatway = paymentGatway;
            this.mapper = mapper;
            paymentGatwaySettings = options.Value;
        }
        public async Task<Result<BasketDto>> CreateOrUpdatePaymentIntentAsync(string basketId, CancellationToken ct = default)
        {
            var basket = await basketRepository.GetBasketAsync(basketId,ct);
            if (basket == null)
                return Result<BasketDto>.Fail(Error.NotFound("Not Found", "Basket Not Found"));
            if(basket.Items.Count == 0)
                return Result<BasketDto>.Fail(Error.NotFound("Not Found", "Basket Empty"));
            if (!basket.DeliveryMethodId.HasValue)
                return Result<BasketDto>.Fail(Error.Validation());
            var deliveryMethod = await unitOfWork.GetRepository<DeliveryMethod, int>().GetByIdAsync(basket.DeliveryMethodId.Value, ct);
            if(deliveryMethod == null)
                return Result<BasketDto>.Fail(Error.NotFound("Not Found", "Delivery Method Not Found"));

            basket.ShippingPrice = deliveryMethod.Price;

            var productIds = basket.Items.Select(X => X.Id).ToHashSet();
            var products = (await unitOfWork.GetRepository<Product, int>().GetAllAsync(new ProductWithIdSpecification(productIds),ct)).ToDictionary(X => X.Id);

            foreach(var item in basket.Items)
            {
                if (!products.TryGetValue(item.Id, out var product))
                    return Result<BasketDto>.Fail(Error.NotFound());
                item.Price = product.Price;
            }

            var subTotal = basket.Items.Sum(i => i.Price * i.Quantity);
            var amount = (long)((subTotal + deliveryMethod.Price) * 100m);

            if(string.IsNullOrEmpty(basket.PaymentIntentId))
            {
                var result = await paymentGatway.CreatePaymentIntentAsync(amount , paymentGatwaySettings.DefaultCurrency, ct);
                basket.PaymentIntentId = result.PaymentIntentId;
                basket.ClientSecret = result.ClientSecret;  
            }
            else
            {
                await paymentGatway.UpdatePaymentIntentAsync(amount, basket.PaymentIntentId, ct);
            }
            await basketRepository.CreateOrUpdateBasketAsync(basket);
            return Result<BasketDto>.Ok(mapper.Map<BasketDto>(basket));
        }
    }
}
