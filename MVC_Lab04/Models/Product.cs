using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace MVC_Lab04.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]

        [Remote(action: "CheckTitle",
                controller: "Product",
                ErrorMessage = "Title already exists")]

        public string Title { get; set; }

        public string Description { get; set; }

        [Range(1, 100000)]
        public double Price { get; set; }

        [Range(1, 1000)]
        public int Count { get; set; }

        [FutureDate]
        public DateTime ExpiryDate { get; set; }

        public int CategoryId { get; set; }

        public Category? Category { get; set; }

        public string? ImageName { get; set; }
    }
}