using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductCategory.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        [Required(ErrorMessage="Phai nhap ten san pham"), StringLength(100)]
        public string ? ProductName { get; set; }
        [Required]
        //Gia san pham
        [Range(0.01,10000,ErrorMessage="San pham can co gia tri lown hon khong va nho hon 100000")]
        public decimal ProductPrice { get; set; }
        [ForeignKey("Category")]
        [Required]
        public int CategoryId { get; set; }
        //Navigation property - thuoc tinh dieu huong
        public Category? Category { get; set; }
    }
}
