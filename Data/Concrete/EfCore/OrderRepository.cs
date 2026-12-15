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
    public class OrderRepository : GenericRepository<Order>, IOrderRepository
    {
        public OrderRepository(ShopContext context) : base(context)
        {

        }
        private ShopContext ShopContext
        {
            get { return context as ShopContext; }
        }
        public List<Order> GetOrdersByUserId(string userId)
        {
            return ShopContext.Orders
                .Include(i => i.OrderItems)
                .ThenInclude(i => i.Product)
                .Where(i => i.UserId == userId)
                .OrderByDescending(i => i.OrderDate)
                .ToList();
        }
    }
}
