using System.ComponentModel.DataAnnotations;

namespace MVC_Lab04.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [MinLength(3)]
        public string Name { get; set; }

        public List<Product>? Products { get; set; }
    }
}