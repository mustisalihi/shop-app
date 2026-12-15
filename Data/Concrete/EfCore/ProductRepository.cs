using Data.Abstract;
using Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Concrete.EfCore
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(ShopContext context): base(context) { }
        private ShopContext ShopContext
        {
            get { return context as ShopContext; }
        }
        public Product GetProductDetails(string url)
        {
            return ShopContext.Products
                    .Where(i => i.Url == url)
                    .Include(i => i.ProductCategories) //left join to access category
                    .ThenInclude(i => i.Category)
                    .FirstOrDefault();
        }
        public Product GetByIdWithCategories(int id)
        {
            return ShopContext.Products
                .Where(i => i.ProductId == id)
                .Include(i => i.ProductCategories)
                .ThenInclude(i => i.Category)
                .FirstOrDefault();
        }
        public List<Product> GetProductsByCategory(string name, int page, int pageSize)
        {
            var products = ShopContext.Products.Where(i => i.IsApproved).AsQueryable();
            if (!string.IsNullOrEmpty(name))
            {
                products = products
                    .Include(i => i.ProductCategories)
                    .ThenInclude(i => i.Category)
                    .Where(i => i.ProductCategories.Any(a => a.Category.Url == name));
            }
            return products.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        }
        public int GetCountByCategory(string category)
        {
            var products = ShopContext.Products.Where(i => i.IsApproved).AsQueryable();
            if (!string.IsNullOrEmpty(category))
            {
                products = products
                    .Include(i => i.ProductCategories)
                    .ThenInclude(i => i.Category)
                    .Where(i => i.ProductCategories.Any(a => a.Category.Url == category));
            }
            return products.Count();
        }
        public List<Product> GetHomePageProducts()
        {
            return ShopContext.Products.Where(i => i.IsApproved && i.IsHome).ToList();
        }
        public List<Product> GetSearchResult(string search)
        {
            var products = ShopContext.Products
                    .Where(i => i.IsApproved && (i.Name.ToLower().Contains(search.ToLower()) || i.Description.Contains(search.ToLower()))).AsQueryable();

            return products.ToList();
        }
        public void Update(Product entity, int[] categoryIds)
        {
            var product = ShopContext.Products
                    .Include(i => i.ProductCategories)
                    .FirstOrDefault(i => i.ProductId == entity.ProductId);
            if (product != null)
            {
                product.Name = entity.Name;
                product.Url = entity.Url;
                product.Price = entity.Price;
                product.Description = entity.Description;
                product.ImageUrl = entity.ImageUrl;
                product.IsApproved = entity.IsApproved;
                product.IsHome = entity.IsHome;
                product.ProductCategories = categoryIds.Select(cid => new ProductCategory { ProductId = entity.ProductId, CategoryId = cid }).ToList();
            }
        }
    }
}
