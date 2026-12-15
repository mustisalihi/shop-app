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
    public class CatgoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CatgoryRepository(ShopContext context) : base(context) { }
        private ShopContext ShopContext
        {
            get { return context as ShopContext; }
        }
        public Category GetByIdWithProducts(int categoryId)
        {
            return ShopContext.Categories
                   .Where(i => i.CategoryId == categoryId)
                   .Include(i => i.ProductCategories)
                   .ThenInclude(i => i.Product)
                   .FirstOrDefault();
        }
        public void DeleteFromCategory(int productId, int categoryId)
        {
            ShopContext.Database.ExecuteSqlRaw("DELETE FROM ProductCategory WHERE ProductId = @p0 AND CategoryId = @p1", productId, categoryId);
        }
    }
}
