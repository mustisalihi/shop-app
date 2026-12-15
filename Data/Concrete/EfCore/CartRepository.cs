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
    public class CartRepository : GenericRepository<Cart>, ICartRepository
    {
        public CartRepository(ShopContext context) : base(context) { }
        private ShopContext ShopContext => context as ShopContext;
        public void ClearCart(int cartId)
        {
            ShopContext.Database.ExecuteSqlRaw(@"DELETE FROM CartItems WHERE CartId = @p0", cartId);
        }

        public void DeleteFromCart(int cartId, int productId)
        {
            ShopContext.Database.ExecuteSqlRaw(@"DELETE FROM CartItems WHERE CartId = @p0 AND ProductId = @p1", cartId, productId);
        }

        public Cart GetByUserId(string userId)
        {
            return ShopContext.Carts.Include(i => i.CartItems).ThenInclude(i => i.Product).FirstOrDefault(i => i.UserId == userId);
        }
        public override void Update(Cart entity)
        {
            ShopContext.Carts.Update(entity);
        }
    }
}
