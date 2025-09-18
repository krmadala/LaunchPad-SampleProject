using BusinessEntities;
using System;


namespace WebApi.Models
{
    public class ProductData
    {
        public ProductData(Product product)
        {
            Id = product.Id;
            Name = product.Name;
            Description = product.Description;
            Price = product.Price;
            Quantity = product.Quantity;
            Category = new EnumData(product.CategoryType);
            Status = new EnumData(product.Status);
        }
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal? Price { get; set; }
        public decimal? Quantity { get; set; }
        public EnumData Category { get; set; }
        public EnumData Status { get; set; }

    }

}