using Business.Abstract;
using Data.Abstract;
using Microsoft.AspNetCore.Mvc;
using ShopApp.Models;
using System;

namespace ShopApp.Controllers
{
    public class HomeController : Controller
    {   
        private readonly IProductService _productService;
        public HomeController(IProductService productService)
        {
            this._productService = productService;
        }
        public IActionResult Index()
        {
            var pvm = new ProductListViewModel() { Products = _productService.GetHomePageProducts() };

            return View(pvm);
        }
    }
}
