using System.Collections.Generic;

namespace EcommerceMVC.Models
{
    public class ProductListViewModel
    {
        public List<Product> Products { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public string Query { get; set; } = string.Empty;
        public int? SelectedCategoryId { get; set; }
        public int Page { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
    }
}
