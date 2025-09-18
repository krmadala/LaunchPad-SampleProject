using BusinessEntities;
using Common;
using Data.Repositories;
using System;


namespace Core.Services.Orders
{
    [AutoRegister]
    public class CreateOrderService : ICreateOrderService
    {

        private readonly IOrderRepository _orderRepository;
        private readonly IUpdateOrderService _updateOrderService;

        public CreateOrderService(IOrderRepository orderRepository, IProductRepository productRepository, IUpdateOrderService updateOrderService)
        {
            _orderRepository = orderRepository;
            _updateOrderService = updateOrderService;
        }

        public Order Create(Guid id, Guid productId, int quantity, OrderStatus status)
        {

            Order existOrder = _orderRepository.Get(id);

            if (existOrder != null)
            {
                throw new ArgumentException("Order with the given Id already exists.");
            }

            Order order = new Order()
            {
                Id = (Guid.Empty == id) ? Guid.NewGuid() : id
            };

            order = _updateOrderService.Update(order, productId, quantity, status);
            _orderRepository.Save(order);
            return order;
        }
    }
}
