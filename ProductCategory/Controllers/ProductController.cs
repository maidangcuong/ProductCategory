using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProductCategory.Models;

namespace ProductCategory.Controllers
{
    public class ProductController : Controller
    {
        public object EditProduct { get; private set; }

        // GET: ProductController
        //public ActionResult Index()
        //{
        //    //truy van du lieu //Data.SeedData.Products la danh sach sp
        //    var data = from p in Data.SeedData.Products
        //               join c in Data.SeedData.Categories on p.CategoryId equals c.CategoryId
        //               select new Models.ProductViewModel
        //               {
        //                   ProductId = p.ProductId,
        //                   Productname = p.ProductName,
        //                   Productprice = p.ProductPrice,
        //                   CategoryName = c.CategoryName
        //               };
        //    return View(data);
        //}

        // GET: ProductController/Details/1
        public ActionResult Details(int id)
        {
            var data = (from p in Data.SeedData.Products
                       join c in Data.SeedData.Categories on p.CategoryId equals c.CategoryId
                       where p.ProductId == id
                       select new Models.ProductViewModel
                       {
                           ProductId = p.ProductId,
                           Productname = p.ProductName,
                           Productprice = p.ProductPrice,
                           CategoryName = c.CategoryName
                       }).FirstOrDefault();
            return View(data);
        }

        // GET: ProductController/Create
        public ActionResult Create()
        {
            ViewBag.Categories=new SelectList(Data.SeedData.Categories,"CategoryId","CategoryName");
            return View();
        }

        // POST: ProductController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Models.Product newProduct)
        {
            if (ModelState.IsValid)
            {
                newProduct.ProductId = Data.SeedData.Products.Max(p => p.ProductId) + 1;
                Data.SeedData.Products.Add(newProduct);
                return RedirectToAction(nameof(Index));
            }
            return View();
        }

        // GET: ProductController/Edit/5
        public ActionResult Edit(int id)
        {
            var product = Data.SeedData.Products.FirstOrDefault(p => p.ProductId == id);//Tim san pham can chinh sua theo id
            if (product == null)//Neu khong tim thay san pham, tra ve trang loi 404 Not Found
            {
                return NotFound();
            }
            //Neu tim thay san pham, hien thi form chinh sua san pham va truyen danh sach danh muc de nguoi dung chon lai neu muon thay doi danh muc cua san pham
            ViewBag.CategoryId = new SelectList(Data.SeedData.Categories, "CategoryId", "CategoryName", product.CategoryId);
            return View(product);
        }

        // POST: ProductController/Edit/5
        // POST: ProductController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Product EditProduct)
        {
            if (ModelState.IsValid)
            {
                //Simulate cap nhat san pham trong csdl
                //Tim san pham can cap nhat theo id va cap nhat lai thong tin san pham
                var existingProduct = Data.SeedData.Products.FirstOrDefault(p => p.ProductId == EditProduct.ProductId);
                //Neu tim thay san pham, cap nhat lai thong tin san pham
                if (existingProduct != null)
                {
                    existingProduct.ProductName = EditProduct.ProductName;
                    existingProduct.ProductPrice = EditProduct.ProductPrice;
                    existingProduct.CategoryId = EditProduct.CategoryId;
                }
                return RedirectToAction(nameof(Index));
            }
            //Neu du lieu khong hop le, hien thi lai form chinh sua san pham va truyen lai danh sach danh muc de nguoi dung chon lai neu muon thay doi danh muc cua san pham
            ViewBag.CategoryId = new SelectList(Data.SeedData.Categories, "CategoryId", "CategoryName", EditProduct.CategoryId);
            return View();

        }


        // GET: ProductController/Delete/5
        public ActionResult Delete(int id)
        {
            var product = Data.SeedData.Products.FirstOrDefault(p => p.ProductId == id);//Tim san pham can xoa theo id
            if (product == null)//Neu khong tim thay san pham, tra ve trang loi 404 Not Found
            {
                return NotFound();
            }
            return View(product);
        }

        // POST: ProductController/Delete/5

        // POST: ProductController/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var product = Data.SeedData.Products.FirstOrDefault(p => p.ProductId == id);//Tim san pham can xoa theo id
            if (product == null)//Neu ko tim thay san pham, hien thi 404
            {
                return NotFound();
            }
            Data.SeedData.Products.Remove(product);//Xoa san pham khoi danh sach san pham
            return RedirectToAction(nameof(Index));

        }
        // GET: ProductController
        public ActionResult Index(string searchString)
        {
            // Lấy toàn bộ truy vấn ban đầu
            var query = from p in Data.SeedData.Products
                        join c in Data.SeedData.Categories on p.CategoryId equals c.CategoryId
                        select new Models.ProductViewModel
                        {
                            ProductId = p.ProductId,
                            Productname = p.ProductName,
                            Productprice = p.ProductPrice,
                            CategoryName = c.CategoryName
                        };

            // Nếu người dùng nhập chuỗi tìm kiếm, tiến hành lọc
            if (!string.IsNullOrEmpty(searchString))
            {
                // Chuyển về ToLower để tìm kiếm không phân biệt hoa thường
                query = query.Where(p => p.Productname.ToLower().Contains(searchString.ToLower()));
            }

            // Lưu lại từ khóa vào ViewData để hiển thị lại trên ô nhập liệu ở View
            ViewData["CurrentFilter"] = searchString;

            return View(query.ToList());
        }
    }
}
