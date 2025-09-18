using BusinessEntities;
using Common;
using Data.InMemoryDB;
using System;
using System.Collections.Generic;
using System.Linq;


namespace Data.Repositories
{
    [AutoRegister]
    public class OrderRepository : IOrderRepository
    {
        private readonly InMemoryStore _memoryStore;

        public OrderRepository(InMemoryStore memoryStore)
        {
            _memoryStore = memoryStore;
        }
        public Order Save(Order entity)
         {
            _memoryStore.Orders.Add(entity);
            return entity;
         }

        public bool Delete(Order entity)
        {
          return _memoryStore.Orders.Remove(entity);           
        }

        public Order Get(Guid id)
        {
           return _memoryStore.Orders.FirstOrDefault(p => p.Id == id);
        }

        public IEnumerable<Order> GetOrders(Guid? orderId = null, Guid? productId = null, OrderStatus? status = null)
        {
            var query = _memoryStore.Orders.AsQueryable();

            if (orderId.HasValue)
                query = query.Where(p => p.Id == orderId.Value);
            if (productId.HasValue)
                query = query.Where(p => p.ProductId == productId.Value);
            if (status.HasValue)
                query = query.Where(p => p.Status == status.Value);

            return query.ToList();
            
        }

        public bool DeleteAll()
        {
            _memoryStore.Orders.Clear();
            return true;
        }


    }
}
