using BusinessEntities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Repositories
{
    public interface IProductRepository
    {
        Product Save(Product entity);               
        Product Get(Guid id);       
        IEnumerable<Product> GetProducts(Guid? id = null, string name = null, CategoryTypes? category = null, ProductStatus? status = null);
        bool Delete(Product entity);
        bool DeleteAll();
    }
}
