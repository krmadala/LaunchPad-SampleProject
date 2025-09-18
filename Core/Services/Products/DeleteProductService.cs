using BusinessEntities;
using Common;
using Data.Repositories;
using System;


namespace Core.Services.Products
{
    [AutoRegister]
    public class DeleteProductService : IDeleteProductService
    {
        private readonly IProductRepository _productRepository;

        public DeleteProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public bool Delete(Guid id)
        {
            Product product = _productRepository.Get(id);

            if (product == null)
                throw new ArgumentException("Invalid Product ID", nameof(id));

            return _productRepository.Delete(product);
        }

        public bool DeleteAll()
        {
            return _productRepository.DeleteAll();
        }

    }
}
