using AutoMapper;
using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.OrdersDtos;
using ECommerce.Application.Specification;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Orders;
using ECommerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public OrderService(IBasketRepository basketRepository , IUnitOfWork unitOfWork , IMapper mapper)
        {
            _basketRepository = basketRepository;
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }
        public async Task<Result<OrderToReturnDto>> CreateOrderAsync(OrderDto orderDto, string email, CancellationToken ct = default)
        {
            //Items [Order Items] => Basket
            var basket = await _basketRepository.GetBasketAsync(orderDto.BasketId, ct);
            if (basket == null)
                return Result<OrderToReturnDto>.Fail(Error.NotFound("Not Found", "Basket With This Id Not Found"));

            if (basket.Items.Count == 0)
                return Result<OrderToReturnDto>.Fail(Error.Validation("Validation", "Basket is Empty!"));

            var orderItems = new List<OrderItem>(basket.Items.Count);
            var ProductIds = basket.Items.Select(X => X.Id).ToHashSet();
            var products = ( await unitOfWork.GetRepository<Product, int>()
                .GetAllAsync(new ProductWithIdSpecification(ProductIds), ct)).ToDictionary(X => X.Id);

            foreach (var item in basket.Items)
            {
                if(!products.TryGetValue(item.Id , out var product))
                    return Result<OrderToReturnDto>.Fail(Error.NotFound("Not Found", "Product Not Found"));

                orderItems.Add(new OrderItem
                {
                    Price = product.Price,
                    Quantity = item.Quantity,
                    Product = new ProductItemOrdered()
                    { 
                        PictureUrl = product.PictureUrl,
                        ProductId = product.Id,
                        ProductName = product.Name,
                    }

                });
            }
            //Ship To Address
            var orderAddress = mapper.Map<OrderAddress>(orderDto.ShipToAddress);

            //Delivery Method
            var deliveryMethod = await unitOfWork.GetRepository<DeliveryMethod, int>()
                .GetByIdAsync(orderDto.DeliveryMethodId);
            if (deliveryMethod == null)
                return Result<OrderToReturnDto>.Fail(Error.NotFound("Not Found" ,"Delivery Method Not Found!"));

            //Sub Total
            //Product Price * Quantity
            var subTotal = orderItems.Sum(X => X.Quantity * X.Price);

            //Create Order
            var order = new Order(email, orderAddress, orderItems, deliveryMethod, subTotal);
            unitOfWork.GetRepository<Order , Guid>().Add(order);
            var result = await unitOfWork.SaveChangesAsync(ct);

            if(result == 0)
            {
                return Result<OrderToReturnDto>.Fail(Error.Failure(description: "Cannot Add Order"));
            }
            else
            {
                await _basketRepository.DeleteBasketAsync(orderDto.BasketId, ct);
                return Result<OrderToReturnDto>.Ok(mapper.Map<OrderToReturnDto>(order));
            }

        }

        public async Task<Result<IReadOnlyList<OrderToReturnDto>>> GetAllOrderForSpecificUser(string email, CancellationToken ct = default)
        {
            var orders =await unitOfWork.GetRepository<Order, Guid>().GetAllAsync(new OrderSpecification(email) , ct);
            if (orders.Any())
            {
                return Result<IReadOnlyList<OrderToReturnDto>>.Ok(mapper.Map<IReadOnlyList<OrderToReturnDto>>(orders));
            }
            else
            {
                return Result<IReadOnlyList<OrderToReturnDto>>.Fail(Error.NotFound());
            }
        }

        public async Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMethodAsync(CancellationToken ct = default)
        {
            var deliverMethods = await unitOfWork.GetRepository<DeliveryMethod , int>().GetAllAsync(ct);
            if (deliverMethods.Any())
                return Result<IReadOnlyList<DeliveryMethodDto>>.Ok(mapper.Map<IReadOnlyList<DeliveryMethodDto>>(deliverMethods));
            else
                return Result<IReadOnlyList<DeliveryMethodDto>>.Fail(Error.NotFound("Not Found", "Delivery Methods Not Found"));
        }

        public async Task<Result<OrderToReturnDto>> GetOrderByIdAndEmailUserAsync(Guid id,string email, CancellationToken ct = default)
        {
            var order = await unitOfWork.GetRepository<Order, Guid>().GetByIdAsync(new OrderSpecification(id, email), id , ct);
            if (order == null)
            {
                return Result<OrderToReturnDto>.Fail(Error.NotFound());
            }
            else
            {
                return Result<OrderToReturnDto>.Ok(mapper.Map<OrderToReturnDto>(order));
            }
        }
    }
}
