using BusinessEntities;
using System;
using System.ComponentModel.DataAnnotations;


namespace WebApi.Models
{
    public class ProductModel
    {
        
        public Guid Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal? Price { get; set; }
        public int? Quantity { get; set; }
        [Required(ErrorMessage = "Category is required")]
        [EnumDataType(typeof(CategoryTypes), ErrorMessage = "Invalid category selected")]
        public CategoryTypes Category { get; set; }
        [Required(ErrorMessage = "Status is required")]
        [EnumDataType(typeof(ProductStatus), ErrorMessage = "Invalid status selected")]
        public ProductStatus Status { get; set; }
    }
}