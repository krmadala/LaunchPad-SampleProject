using BusinessEntities;
using System;
using System.ComponentModel.DataAnnotations;


namespace WebApi.Models.Orders
{
    public class OrderModel
    {
        public Guid Id { get; set; }
        [Required(ErrorMessage = "Product id is required")]
        public Guid ProductId { get; set; }
        [Required(ErrorMessage = "Quantity is required")]
        public int Quantity { get; set; }
        [Required(ErrorMessage = "Status is required")]
        [EnumDataType(typeof(OrderStatus), ErrorMessage = "Invalid status selected")]
        public OrderStatus Status { get; set; }
        public decimal? TotalPrice { get; set; }
    }
}