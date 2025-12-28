using Microsoft.AspNetCore.Mvc;
using My_Shop.DataAccess.Data;
using My_Shop.Entities.Models;
using My_Shop.Entities.Repositories;


namespace My_Shop.web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly IUnitOfWork _unitofwork;
        public CategoryController(IUnitOfWork unitofwork)
        {
                _unitofwork = unitofwork;
        }

        public IActionResult Index()
        {
            var cate = _unitofwork.Categories.GetAll();

            return View(cate);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Category category)
        {
            if (!ModelState.IsValid)
            {
                return View(category);
            }
            _unitofwork.Categories.Add(category);
            _unitofwork.Save();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int? id)
        {
           var item = _unitofwork.Categories.GetByexp(c => c.Id == id);
            if (item == null)
            {
                NotFound();
            }

            return View(item);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Category category)
        {
            if (!ModelState.IsValid)
            {
                return View(category);
            }
           _unitofwork.Categories.Update(category);
              _unitofwork.Save();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int? id)
        {
            var item = _unitofwork.Categories.GetByexp(c => c.Id == id);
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
            var item = _unitofwork.Categories.GetByexp(c => c.Id == id);
            if (item == null)
            {
                NotFound();
            }
            _unitofwork.Categories.Delete(item);
            _unitofwork.Save();
            return RedirectToAction("Index");
        }
    }
}
