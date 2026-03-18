using System.ComponentModel.DataAnnotations;

namespace ProductCategory.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        [Required]
        public string ? CategoryName { get; set; }
        //Navigation property - thuoc tinh dieu huong
        public ICollection<Product>? Products { get; set; }
        //Co the dung List<Product> thay vi ICollection<Product>
        //de khai bao thuoc tinh dieu huong,
        //nhung su dung ICollection<Product> se giup cho viec truy xuat du lieu nhanh hon va linh hoat hon khi lam viec voi cac bo suu tap du lieu lon.
        //List<Product> products = new List<Product> {
        //    new Product { CategoryId = 01, ProductId = 1, ProductName = "Iphone 14 Pro Max", ProductPrice = 30000 }
        //};
    }
}
