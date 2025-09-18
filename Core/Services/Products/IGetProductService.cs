using System;
using System.Collections.Generic;
using BusinessEntities;

namespace Core.Services.Products
{
    public interface IGetProductService
    {
        Product Get(Guid id);
        IEnumerable<Product> GetProducts(Guid? id = null, string name = null, CategoryTypes? category = null, ProductStatus? status = null);
    }
}