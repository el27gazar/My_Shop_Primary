using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using My_Shop.DataAccess.Data;
using My_Shop.Entities.Models;
using My_Shop.Entities.Repositories;


namespace My_Shop.web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller

    {
        private readonly IWebHostEnvironment _hostEnvironment;
        private readonly IUnitOfWork _unitofwork;
        public ProductController(IUnitOfWork unitofwork,IWebHostEnvironment hostEnvironment)
        {
                _unitofwork = unitofwork;
                _hostEnvironment = hostEnvironment;
        }

        public IActionResult Index()
        {
            var prods = _unitofwork.Products.GetAll(IncWord:"Category");

            return View(prods);
        }

        //------------------------------
        public SelectList GetCategoryListForDropDown()
        {
            var categories = _unitofwork.Categories.GetAll();
            return new SelectList(categories, "Id", "Name");
        }
        //--------------------------------
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.CategoryList = GetCategoryListForDropDown();

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product,IFormFile file)
        {

            if (!ModelState.IsValid)
            {
                ViewBag.CategoryList = GetCategoryListForDropDown();
                return View(product);
            }
            var rootpath = _hostEnvironment.WebRootPath;
            if (file != null)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var uploadPath = Path.Combine(rootpath, @"images/product", fileName);
                using (var fileStream = new FileStream(uploadPath, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }
                product.imgUrl = @"/images/product/" + fileName;
            }
            _unitofwork.Products.Add(product);
            _unitofwork.Save();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int? id)
        {
            ViewBag.CategoryList = GetCategoryListForDropDown();
            var item = _unitofwork.Products.GetByexp(c => c.Id == id);
            if (item == null)
            {
                NotFound();
            }

            return View(item);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Product product, IFormFile? file)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }
            var rootpath = _hostEnvironment.WebRootPath;
            if (file != null)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var uploadPath = Path.Combine(rootpath, @"images/product", fileName);


                if (product.imgUrl != null)
                {
                    var oldimg = Path.Combine(rootpath, product.imgUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldimg))
                    {
                        System.IO.File.Delete(oldimg);
                    }
                }
                using (var fileStream = new FileStream(uploadPath, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }
                product.imgUrl = @"/images/product/" + fileName;
            }
            _unitofwork.Products.Update(product);
              _unitofwork.Save();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int? id)
        {
            ViewBag.CategoryList = GetCategoryListForDropDown();
            var item = _unitofwork.Products.GetByexp(c => c.Id == id);
            if (item == null)
            {
                NotFound();
            }
            return View(item);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int? id)
        {
            var item = _unitofwork.Products.GetByexp(c => c.Id == id);
            if (item == null)
            {
                NotFound();
            }
            _unitofwork.Products.Delete(item);
            _unitofwork.Save();
            return RedirectToAction("Index");
        }
    }
}
