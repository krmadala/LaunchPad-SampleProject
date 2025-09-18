using BusinessEntities;
using Common;
using Data.Repositories;
using System;
using System.Collections.Generic;


namespace Core.Services.Orders
{
    [AutoRegister]
    public class GetOrderService : IGetOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public GetOrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public Order Get(Guid id)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("Invalid Order ID");

            return _orderRepository.Get(id);
        }

        public IEnumerable<Order> GetOrders(Guid? orderId = null, Guid? productId = null, OrderStatus? status = null)
        {
            return _orderRepository.GetOrders(orderId, productId, status);
        }
    }
}
