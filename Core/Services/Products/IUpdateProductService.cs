using BusinessEntities;
using System;
using System.Collections.Generic;

namespace Core.Services.Products
{
    public interface IUpdateProductService
    {
        Product Update(Product product, string name, string description, CategoryTypes category, ProductStatus status, decimal? price, int? quantity);
        void Update(Product product, int quantity);
    }
}