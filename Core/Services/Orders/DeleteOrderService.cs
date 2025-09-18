using BusinessEntities;
using Common;
using Data.Repositories;
using System;


namespace Core.Services.Orders
{
    [AutoRegister]
    public class DeleteOrderService : IDeleteOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public DeleteOrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public bool Delete(Guid id)
        {
            Order order = _orderRepository.Get(id);

            if (order == null)
                throw new ArgumentException("Invalid Order ID", nameof(id));

            return _orderRepository.Delete(order);
        }

        public bool DeleteAll()
        {
            return _orderRepository.DeleteAll();
        }

    }
}
