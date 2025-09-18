using BusinessEntities;
using System;


namespace Core.Services.Orders
{
    public interface IUpdateOrderService
    {
        Order Update(Order order, Guid productId, int quantity, OrderStatus status);
    }
}