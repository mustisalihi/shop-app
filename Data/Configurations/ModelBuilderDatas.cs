using Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Configurations
{
    public static class ModelBuilderDatas
    {
        public static void Seed(this ModelBuilder builder)
        {
            builder.Entity<Product>().HasData(
               new Product { ProductId = 1, Name = "iPhone X", Url = "iphone-x", Price = 1500, Description = "first ever iphone without touch id", ImageUrl = "1.jpg", IsApproved = false },
               new Product { ProductId = 2, Name = "iPhone 15", Url = "iphone-15", Price = 2550, Description = "first ever iphone with type-c", ImageUrl = "7.jpg", IsApproved = true },
               new Product { ProductId = 3, Name = "iPhone 15 Pro", Url = "iphone-15-pro", Price = 3600, Description = "first ever iphone with type-c", ImageUrl = "8.jpg", IsApproved = true },
               new Product { ProductId = 4, Name = "iPhone 15 Pro Max", Url = "iphone-15-pro-max", Price = 3700, Description = "first ever iphone with type-c", ImageUrl = "9.jpg", IsApproved = true },
               new Product { ProductId = 5, Name = "Apple Watch Ultra 2", Url = "apple-watch-ultra-2", Price = 3100, Description = "first ever iphone with type-c", ImageUrl = "12.jpg", IsApproved = true },
               new Product { ProductId = 6, Name = "Apple Watch Series 9 (41mm)", Url = "apple-watch-series-9", Price = 2700, Description = "first ever iphone with type-c", ImageUrl = "13.jpg", IsApproved = true },
               new Product { ProductId = 7, Name = "Apple Watch Series 7 (41mm)", Url = "apple-watch-series-7", Price = 2300, Description = "first ever iphone with type-c", ImageUrl = "16.jpg", IsApproved = false },
               new Product { ProductId = 8, Name = "iPad Pro 12.9 (6th Gen)", Url = "ipad-pro-6th-gen", Price = 3100, Description = "ipad with apple chip", ImageUrl = "17.jpg", IsApproved = true },
               new Product { ProductId = 9, Name = "iPhone 11", Url = "iPhone-11", Price = 2500, Description = "the most popular iphone ever", ImageUrl = "22.jpg", IsApproved = true }
            );
            builder.Entity<Category>().HasData(
                new Category() { CategoryId = 1, Name = "Phone", Url = "phone" },
                new Category() { CategoryId = 2, Name = "Watch", Url = "watch" },
                new Category() { CategoryId = 3, Name = "Ipad", Url = "ipad" },
                new Category() { CategoryId = 4, Name = "Laptop", Url = "laptop" },
                new Category() { CategoryId = 5, Name = "Electronic", Url = "electronic" }
            );
            builder.Entity<ProductCategory>().HasData(
                new ProductCategory() { ProductId = 1, CategoryId = 1 },
                new ProductCategory() { ProductId = 2, CategoryId = 1 },
                new ProductCategory() { ProductId = 2, CategoryId = 5 },
                new ProductCategory() { ProductId = 3, CategoryId = 1 },
                new ProductCategory() { ProductId = 3, CategoryId = 5 },
                new ProductCategory() { ProductId = 4, CategoryId = 1 },
                new ProductCategory() { ProductId = 5, CategoryId = 2 },
                new ProductCategory() { ProductId = 5, CategoryId = 5 },
                new ProductCategory() { ProductId = 6, CategoryId = 2 },
                new ProductCategory() { ProductId = 8, CategoryId = 3 },
                new ProductCategory() { ProductId = 9, CategoryId = 1 }
            );
        }
    }
}
