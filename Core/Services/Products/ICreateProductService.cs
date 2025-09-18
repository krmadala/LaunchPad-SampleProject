using System;
using System.Collections.Generic;
using BusinessEntities;

namespace Core.Services.Products
{
    public interface ICreateProductService
    {
        Product Create(Guid id, string name, string description, CategoryTypes category, ProductStatus status, decimal? price, int? quantity);
    }
}