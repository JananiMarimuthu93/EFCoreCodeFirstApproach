using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        public string? CategoryName { get; set; }

        // Navigation Property (use generic type for IList)
        public IList<Course> Courses { get; set; } = new List<Course>();
    }
}
