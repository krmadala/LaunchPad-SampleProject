using BusinessEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Data.InMemoryDB
{
    public class InMemorySession : IInMemorySession
    {

        private readonly InMemoryStore _store;
        private readonly Dictionary<Guid, object> _trackEntities = new Dictionary<Guid, object>();
        private readonly List<KeyValuePair<Type, Guid>> _deleteEntities = new List<KeyValuePair<Type, Guid>>();
        private readonly List<Type> _deleteAllEntities = new List<Type>();
        public InMemorySession(InMemoryStore store)
        {
            _store = store;
        }

        public void Add<T>(T entity) where T : class
        {
            var idProp = typeof(T).GetProperty("Id");
            var id = (Guid)idProp.GetValue(entity);
            _trackEntities[id] = entity;
        }

        public T Get<T>(Guid id) where T : class
        {
            object entity = null;

            if (typeof(T) == typeof(Product))
                entity = _store.Products.FirstOrDefault(x => x.Id == id);
            else if (typeof(T) == typeof(Order))
                entity = _store.Orders.FirstOrDefault(x => x.Id == id);

            if (entity == null) return null;

            _trackEntities[id] = entity;
            return (T)entity;
        }
        
        public IEnumerable<T> GetAll<T>() where T : class
        {
            if (typeof(T) == typeof(Product))
                return (IEnumerable<T>)_store.Products;
            if (typeof(T) == typeof(Order))
                return (IEnumerable<T>)_store.Orders;

            return Enumerable.Empty<T>();
        }

        public void Delete<T>(Guid id) where T : class
        {
            _deleteEntities.Add(new KeyValuePair<Type, Guid>(typeof(T), id));
        }

        public void DeleteAll<T>() where T : class
        {
            _deleteAllEntities.Add(typeof(T));
        }

        public void SaveChanges()
        {
            foreach (var kvp in _trackEntities)
            {
                var entity = kvp.Value;

                var product = entity as Product;
                if (product != null)
                {
                    var existing = _store.Products.FirstOrDefault(x => x.Id == product.Id);
                    if (existing != null) _store.Products.Remove(existing);
                    _store.Products.Add(product);
                    continue;
                }

                var order = entity as Order;
                if (order != null)
                {
                    var existing = _store.Orders.FirstOrDefault(x => x.Id == order.Id);
                    if (existing != null) _store.Orders.Remove(existing);
                    _store.Orders.Add(order);
                }
            }

            foreach (KeyValuePair<Type, Guid> del in _deleteEntities)
            {
                if (del.Key == typeof(Product))
                {
                    var item = _store.Products.FirstOrDefault(x => x.Id == del.Value);
                    if (item != null) _store.Products.Remove(item);
                }
                else if (del.Key == typeof(Order))
                {
                    var item = _store.Orders.FirstOrDefault(x => x.Id == del.Value);
                    if (item != null) _store.Orders.Remove(item);
                }
            }

            foreach (Type type in _deleteAllEntities)
            {
                if (type == typeof(Product))
                    _store.Products.Clear();
                else if (type == typeof(Order))
                    _store.Orders.Clear();
            }

            _trackEntities.Clear();
            _deleteEntities.Clear();
            _deleteAllEntities.Clear();
        }
    }

}
