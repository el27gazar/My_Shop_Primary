using Microsoft.AspNetCore.Mvc;
using My_Shop.Entities.Repositories;
using My_Shop.Entities.ViewModels;

namespace My_Shop.web.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public HomeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
           var items = _unitOfWork.Products.GetAll(IncWord: "Category");
            return View(items);
        }

        public IActionResult Details(int id)
        {
            ShoppingCart cart= new ShoppingCart()
            {
                Product = _unitOfWork.Products.GetByexp(u => u.Id == id, IncWord: "Category"),
                Count = 1
            };

            return View(cart);
        }

        }
}
