using BusinessEntities;
using Common;
using Data.Indexes;
using Data.InMemoryDB;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Xml.Linq;

namespace Data.Repositories
{
    [AutoRegister]
    public class ProductRepository : IProductRepository
    {
        private readonly IInMemorySession _session;

        public ProductRepository(IInMemorySession session)
        {
            _session = session;
        }

        public Product Save(Product entity)
        {
            _session.Add(entity);
            return entity;
        }

        public bool Delete(Product entity)
        {
            _session.Delete<Product>(entity.Id);
            return true;
        }

        public Product Get(Guid id)
        {
           return _session.Get<Product>(id);
            
        }

        public IEnumerable<Product> GetProducts(Guid? id = null, string name = null, CategoryTypes? category = null, ProductStatus? status = null)
        {
            return _session.GetAll<Product>()
                     .Where(p =>
                         (!id.HasValue || p.Id == id.Value) &&
                         (string.IsNullOrWhiteSpace(name) || p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) &&
                         (!category.HasValue || p.CategoryType == category.Value) &&
                         (!status.HasValue || p.Status == status.Value)
                     )
                    .ToList();

        }
        public bool DeleteAll()
        {
            _session.DeleteAll<Product>();
            return true;
        }

    }
}
