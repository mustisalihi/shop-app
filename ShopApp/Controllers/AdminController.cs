using Business.Abstract;
using Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ShopApp.Extentions;
using ShopApp.Identity;
using ShopApp.Models;
using System.Text.Json.Serialization;

namespace ShopApp.Controllers
{
    [Authorize(Roles = "admin")]
    public class AdminController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        public AdminController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }
        public IActionResult ProductList()
        {
            return View(new ProductListViewModel()
            {
                Products = _productService.GetAll()
            });
        }
        public IActionResult CategoryList()
        {
            return View(new CategoryListViewModel()
            {
                Categories = _categoryService.GetAll()
            });
        }
        [HttpGet]
        public IActionResult CreateProduct()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateProduct(ProductModel model, IFormFile file)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var entity = new Product()
            {
                Name = model.Name,
                Url = model.Url,
                Price = model.Price,
                Description = model.Description,
            };
            if (file != null)
            {
                var imageName = await SaveImage(file);
                if (imageName == null)
                {
                    ModelState.AddModelError("file", "Please upload a jpg, png, gif or webp image.");
                    return View(model);
                }
                entity.ImageUrl = imageName;
            }
            else
            {
                ModelState.AddModelError("file", "Please upload an image.");
                return View(model);
            }
            if (!_productService.Create(entity))
            {
                TempData.Put("message", new AlertMessage() { Title = "Error", Message = _productService.ErrorMessage, AlertType = "danger" });
                return View(model);
            }
            TempData.Put("message", new AlertMessage() { Title = $"{entity.Name}", Message = "Product is added.", AlertType = "success" });
            return RedirectToAction("ProductList");
        }
        [HttpGet]
        public IActionResult CreateCategory()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CreateCategory(CategoryModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var entity = new Category()
            {
                Name = model.Name,
                Url = model.Url,
            };
            _categoryService.Create(entity);
            TempData.Put("message", new AlertMessage() { Title = $"{entity.Name}", Message = "Category is added.", AlertType = "success" });
            return RedirectToAction("CategoryList");
        }
        [HttpGet]
        public IActionResult EditProduct(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var entity = _productService.GetByIdWithCategories((int)id);

            if (entity == null)
            {
                return NotFound();
            }
            var model = new ProductModel()
            {
                ProductId = entity.ProductId,
                Name = entity.Name,
                Url = entity.Url,
                Price = entity.Price,
                ImageUrl = entity.ImageUrl,
                Description = entity.Description,
                IsApproved = entity.IsApproved,
                IsHome = entity.IsHome,
                SelectedCategories = entity.ProductCategories.Select(i => i.Category).ToList()
            };
            ViewBag.Categories = _categoryService.GetAll();
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> EditProduct(ProductModel model, int[] categoryIds, IFormFile file)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _categoryService.GetAll();
                return View(model);
            }
            var entity = _productService.GetById(model.ProductId);
            if (entity == null)
            {
                return NotFound();
            }
            entity.Name = model.Name;
            entity.Price = model.Price;
            entity.Url = model.Url;
            entity.ImageUrl = model.ImageUrl;
            entity.Description = model.Description;
            entity.IsApproved = model.IsApproved;
            entity.IsHome = model.IsHome;
            if (file != null)
            {
                var imageName = await SaveImage(file);
                if (imageName == null)
                {
                    ModelState.AddModelError("file", "Please upload a jpg, png, gif or webp image.");
                    ViewBag.Categories = _categoryService.GetAll();
                    return View(model);
                }
                entity.ImageUrl = imageName;
            }
            _productService.Update(entity, categoryIds);
            TempData.Put("message", new AlertMessage() { Title = $"{entity.Name}", Message = "Product is updated.", AlertType = "success" });
            return RedirectToAction("ProductList");
        }
        [HttpGet]
        public IActionResult EditCategory(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var entity = _categoryService.GetByIdWithProducts((int)id);
            if (entity == null)
            {
                return NotFound();
            }
            var model = new CategoryModel()
            {
                CategoryId = entity.CategoryId,
                Name = entity.Name,
                Url = entity.Url,
                Products = entity.ProductCategories.Select(pc=>pc.Product).ToList()
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult EditCategory(CategoryModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var entity = _categoryService.GetById(model.CategoryId);
            if (entity == null)
            {
                return NotFound();
            }
            entity.Name = model.Name;
            entity.Url = model.Url;
            _categoryService.Update(entity);
            TempData.Put("message", new AlertMessage() { Title = $"{entity.Name}", Message = "Category is updated.", AlertType = "success" });

            return RedirectToAction("CategoryList");
        }
        [HttpPost]
        public IActionResult DeleteProduct(int productId)
        {
            var entity = _productService.GetById(productId);
            if (entity == null)
            {
                return NotFound();
            }
            _productService.Delete(entity);
            TempData.Put("message", new AlertMessage() { Title = $"{entity.Name}", Message = "Product is deleted.", AlertType = "danger" });

            return RedirectToAction("ProductList");
        }
        [HttpPost]
        public IActionResult DeleteCategory(int categoryId)
        {
            var entity = _categoryService.GetById(categoryId);
            if (entity == null)
            {
                return NotFound();
            }
            _categoryService.Delete(entity);
            TempData.Put("message", new AlertMessage() { Title = $"{entity.Name}", Message = "Category is deleted.", AlertType = "danger" });

            return RedirectToAction("CategoryList");
        }
        [HttpPost]
        public IActionResult DeleteFromCategory(int productId, int categoryId)
        {
            _categoryService.DeleteFromCategory(productId, categoryId);
            return Redirect("/admin/categories/edit/"+ categoryId);
        }
        private async Task<string> SaveImage(IFormFile file)
        {
            var extention = Path.GetExtension(file.FileName).ToLower();
            if (!new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }.Contains(extention))
            {
                return null;
            }
            var randomName = $"{Guid.NewGuid()}{extention}";
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", randomName);
            using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);
            return randomName;
        }
    }
}
