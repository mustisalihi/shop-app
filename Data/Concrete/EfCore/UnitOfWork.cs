using Data.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Concrete.EfCore
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ShopContext context;
        public UnitOfWork(ShopContext _context) => context = _context;

        private ProductRepository productRepository;
        private CatgoryRepository catgoryRepository;
        private CartRepository cartRepository;
        private OrderRepository orderRepository;
        public IProductRepository Products => productRepository ??= new ProductRepository(context);
        public ICategoryRepository Categories => catgoryRepository ??= new CatgoryRepository(context);
        public ICartRepository Carts => cartRepository ??= new CartRepository(context);
        public IOrderRepository Orders => orderRepository ??= new OrderRepository(context);
        public void Dispose() => context.Dispose();
        public void Save() => context.SaveChanges();
    }
}
