using BusinessEntities;
using Common;
using Data.Repositories;
using System;


namespace Core.Services.Products
{
    [AutoRegister]
    public class CreateProductService : ICreateProductService
    {

        private readonly IProductRepository _productRepository;
        private readonly IUpdateProductService _updateProductService;

        public CreateProductService(IProductRepository productRepository, IUpdateProductService updateProductService)
        {
            _productRepository = productRepository;
            _updateProductService = updateProductService;
        }

        public Product Create(Guid id, string name, string description, CategoryTypes category, ProductStatus status, decimal? price, int? quantity)
        {
            Product existProduct = _productRepository.Get(id);

            if (existProduct != null)
            {
                throw new ArgumentException("Product with the given Id already exists.");
            }

            Product product = new Product()
            {
                Id = (Guid.Empty == id) ? Guid.NewGuid() : id
            };

            _updateProductService.Update(product, name, description, category, status, price, quantity);
            _productRepository.Save(product);
            return product;
        }
    }
}
