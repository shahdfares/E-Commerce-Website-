using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entity.OrderAggregate;
using Talabat.Core.Entity.Products;
using Talabat.Core.RepositoryContract;
using Talabat.Core.ServicesContract;
using Talabat.Core.Specification.OrderSpecs;

namespace Talabat.Application.Orders
{
    public class OrderService : IOrderService
    {
        private readonly IBasketRepository _basketRepo;
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IBasketRepository basketRepo,
                             IUnitOfWork unitOfWork)
        {
            _basketRepo = basketRepo;
            _unitOfWork = unitOfWork;
        }
        public async Task<Order?> CreateOrderAsync(string buyerEmail, string basketId, int deliveryMethodId, Address shippingAddress)
        {
            // 1. Get Basket From BasketRepo

            var basket = await _basketRepo.GetBasketAsync(basketId);

            // 2. Get sleceted items at basket from productRepo     [I will rely only on [an Id and Quantity from basket] ]

            var orderItems = new List<OrderItems>();

            if (basket?.Items?.Count > 0)
            {
                foreach (var item in basket.Items)
                {
                    var product = await _unitOfWork.Repository<Product>().GetEntityAsync(item.Id);

                    var productItemOrdered = new ProductItemOrdered(item.Id, product.Name, product.PictureUrl);

                    var orderItem = new OrderItems(productItemOrdered, product.Price, item.Quantity);

                    orderItems.Add(orderItem);

                } 
            }

            // 3. Subtotal

            var subtotal = orderItems.Sum(orderitem => orderitem.Price * orderitem.Quantity);

            // 4. Get delivery Method from delivery Method Repo

            var deliveryMethod = await _unitOfWork.Repository<DeliveryMethod>().GetEntityAsync(deliveryMethodId);

            var orderRepo = _unitOfWork.Repository<Order>();

            // 5. Create order

            var order = new Order(buyerEmail, shippingAddress, deliveryMethod, orderItems, subtotal);

            await orderRepo.AddAsync(order);

            // 6. Save To Database

            var result = await _unitOfWork.CompleteAsync();

            if (result <= 0)
                return null;

            return order;       
    }
        public async Task<IReadOnlyList<Order>> GetAllOrdersForSpecificUserAsync(string buyerEmail)
        {
            var orderRepo = _unitOfWork.Repository<Order>();

            var orderSpec = new OrderSpecification(buyerEmail);

            var order = await orderRepo.GetAllWithSpecAsync(orderSpec);

            return order;
        }

        public async Task<Order?> GetOrderAsync(int orderId, string buyerEmail)
                   => await _unitOfWork.Repository<Order>().GetEntityWithSpecAsync(new OrderSpecification(orderId, buyerEmail));

        public async Task<IReadOnlyList<DeliveryMethod>> GetDeliveryMethodAsync()
              => await _unitOfWork.Repository<DeliveryMethod>().GetAllAsync();


    }
}
