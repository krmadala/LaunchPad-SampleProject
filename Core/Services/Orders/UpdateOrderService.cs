using BusinessEntities;
using Common;
using Core.Services.Products;
using Data.Repositories;
using System;


namespace Core.Services.Orders
{
    [AutoRegister]
    public class UpdateOrderService : IUpdateOrderService
    {
        private readonly IProductRepository _productRepository;
        private readonly IUpdateProductService _updateProductService;
        public UpdateOrderService(IOrderRepository orderRepository, IProductRepository productRepository, IUpdateProductService updateProductService)
        {
            _productRepository = productRepository;
            _updateProductService = updateProductService;
        }

        public Order Update(Order order, Guid productId, int quantity, OrderStatus status)
        {

            Product product = _productRepository.Get(productId);

            if (product == null)
            {
                throw new ArgumentException("Invalid product id");
            }
            if (!product.Quantity.HasValue || product.Status != ProductStatus.Active)
            {
                throw new ArgumentException("Product unavailable");
            }
            if (product.Quantity.Value < quantity)
            {
                throw new ArgumentException("Product quantity is insufficient");
            }

            order.SetProductId(productId);
            order.SetQuantity(quantity);
            order.SetPrice(product.Price.HasValue ? product.Price.Value : 0);
            order.SetTotal();
            order.SetStatus(status);
            _updateProductService.Update(product, (product.Quantity.Value - quantity));
            return order;

        }
    }
}
