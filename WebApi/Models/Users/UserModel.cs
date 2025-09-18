using BusinessEntities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApi.Models.Users
{
    public class UserModel
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }
        [Range(1, 100, ErrorMessage = "Age must be between 1 and 150")]
        public int Age { get; set; }
        [Required(ErrorMessage = "Type is required")]
        [EnumDataType(typeof(UserTypes), ErrorMessage = "Invalid type selected")]
        public UserTypes Type { get; set; }
        public decimal? AnnualSalary { get; set; }
        public IEnumerable<string> Tags { get; set; }
    }
}