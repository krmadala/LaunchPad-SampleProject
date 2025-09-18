using BusinessEntities;
using Common;
using Core.Services.Users;
using Data.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Services.Products
{
    [AutoRegister]
    public class GetProductService : IGetProductService
    {
        private readonly IProductRepository _productRepository;

        public GetProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public Product Get(Guid id)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("Invalid Product ID");

            return _productRepository.Get(id);
        }

        public IEnumerable<Product> GetProducts(Guid? id = null, string name = null, CategoryTypes? category = null, ProductStatus? status = null)
        {
            return _productRepository.GetProducts(id, name, category, status);
        }
    }
}
