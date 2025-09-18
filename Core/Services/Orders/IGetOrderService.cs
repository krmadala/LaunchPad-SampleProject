using System;
using System.Collections.Generic;
using BusinessEntities;

namespace Core.Services.Orders
{
    public interface IGetOrderService
    {
        Order Get(Guid id);
        IEnumerable<Order> GetOrders(Guid? orderId = null, Guid? productId = null, OrderStatus? status = null);
    }
}