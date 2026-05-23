using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_Lab04.Models;

namespace MVC_Lab04.ViewModels
{
    public class ProductVM
    {
        public Product Product { get; set; }

        public List<SelectListItem>? Categories { get; set; }
    }
}