using Business.Abstract;
using Entity;
using Microsoft.AspNetCore.Mvc;
using ShopApp.Models;

namespace ShopApp.Controllers
{
    public class ShopController : Controller
    {
        private readonly IProductService _productService;
        public ShopController(IProductService productService)
        {
            this._productService = productService;
        }
        public IActionResult List(string category, int page=1)
        {
            const int pageSize = 3;
            var pvm = new ProductListViewModel()
            {
                PageInfo = new PageInfo()
                {
                    TotalItems = _productService.GetCountByCategory(category),
                    CurrentCategory = category,
                    ItemsPerPage = pageSize,
                    CurrentPage = page
                },
                Products = _productService.GetProductsByCategory(category, page, pageSize)
            };
            return View(pvm);
        }
        public IActionResult Details(string url)
        {
            if(url == null)
            {
                return NotFound();
            }
            Product product = _productService.GetProductDetails(url);
            if(product == null)
            {
                return NotFound();
            }
            return View(new ProductDetailModel
            {
                Product = product,
                Categories = product.ProductCategories.Select(i=>i.Category).ToList()
            });
        }
        public IActionResult Search(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
            {
                return Redirect("/products");
            }
            var pvm = new ProductListViewModel()
            {
                Products = _productService.GetSearchResult(q)
            };
            return View(pvm);
        }
    }
}
