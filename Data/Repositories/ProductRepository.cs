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
        private readonly InMemoryStore _memoryStore;

        public ProductRepository(InMemoryStore memoryStore)
        {
            _memoryStore = memoryStore;
        }

         public Product Save(Product entity)
        {
            _memoryStore.Products.Add(entity);
            return entity;
        }

        public bool Delete(Product entity)
        {
           return _memoryStore.Products.Remove(entity);
        }

        public Product Get(Guid id)
        {
           return _memoryStore.Products.FirstOrDefault(p => p.Id == id);
        }

        public IEnumerable<Product> GetProducts(Guid? id = null, string name = null, CategoryTypes? category = null, ProductStatus? status = null)
        {
            return _memoryStore.Products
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
            _memoryStore.Products.Clear();
            return true;
        }

    }
}
