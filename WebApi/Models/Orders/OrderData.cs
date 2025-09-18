using BusinessEntities;
using System;


namespace WebApi.Models
{

    public class OrderData
    {
        public OrderData(Order order)
        {
            Id = order.Id;
            ProductId = order.ProductId;
            UnitPrice = order.UnitPrice;
            Quantity = order.Quantity;
            Status = new EnumData(order.Status);
            TotalPrice = order.TotalPrice;
        }
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public decimal? UnitPrice { get; set; }
        public int? Quantity { get; set; }
        public decimal? TotalPrice { get; set; }
        public EnumData Status { get; set; }

    }

}