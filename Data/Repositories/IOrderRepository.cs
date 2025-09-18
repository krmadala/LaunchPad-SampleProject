using BusinessEntities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Repositories
{
    public interface IOrderRepository
    {
        Order Save(Order entity);       
        Order Get(Guid id);       
        IEnumerable<Order> GetOrders(Guid? orderId = null, Guid? productId = null, OrderStatus? status = null);
        bool Delete(Order entity);
        bool DeleteAll();
    }
}
