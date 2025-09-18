using BusinessEntities;
using Common;
using Data.Repositories;
using System;
using System.Linq;

namespace Core.Services.Products
{
    [AutoRegister]
    public class UpdateOrderService : IUpdateProductService
    {
        private readonly IProductRepository _productRepository;

        public UpdateOrderService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public Product Update(Product product, string name, string description, CategoryTypes category, ProductStatus status, decimal? price, int? quantity)
        {

            if (_productRepository.GetProducts(null, name)
                .Any(c => c.Id != product.Id && c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ArgumentException("Product with given name already exists.");
            }

            product.SetName(name);
            product.SetDescription(description);
            product.SetPrice(price);
            product.SetQuantity(quantity);
            product.SetCategory(category);
            product.SetStatus(status);

            return product;
        }

        public void Update(Product product, int quantity)
        {
            product.SetQuantity(quantity);
        }
    }
}
