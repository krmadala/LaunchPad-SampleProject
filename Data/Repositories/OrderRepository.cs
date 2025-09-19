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
        private readonly IInMemorySession _session;

        public OrderRepository(IInMemorySession session)
        {
            _session = session;
        }
        public Order Save(Order entity)
         {
            _session.Add(entity);
            return entity;
         }

        public bool Delete(Order entity)
        {
            _session.Delete<Order>(entity.Id);
            return true;
        }

        public Order Get(Guid id)
        {
            return _session.Get<Order>(id);
        }

        public IEnumerable<Order> GetOrders(Guid? orderId = null, Guid? productId = null, OrderStatus? status = null)
        {
            var query = _session.GetAll<Order>().AsQueryable();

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
            _session.DeleteAll<Order>();
            return true;
        }


    }
}
