using ProductCategory.Models;

namespace ProductCategory.Data
{
    public class SeedData
    {
        //gia lap du lieu csdl cho Category
        public static List<Category> Categories=new List<Category> {
            new Category { CategoryId = 1, CategoryName = "Dien thoai" },
            new Category { CategoryId = 2, CategoryName = "Laptop" },
            new Category { CategoryId = 3, CategoryName = "Tablet" }
        };
        //gia lap du lieu Products
        public static List<Product> Products = new List<Product>
        {
            new Product { ProductId = 1, ProductName = "Iphone 14 Pro Max", ProductPrice = 30000, CategoryId = 1 },
            new Product { ProductId = 2, ProductName = "Samsung Galaxy S23 Ultra", ProductPrice = 25000, CategoryId = 2 },
            new Product { ProductId = 3, ProductName = "Samsung Galaxy S25 Ultra", ProductPrice = 55000, CategoryId = 3 }
        };

    }
}
