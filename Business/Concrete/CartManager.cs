using Business.Abstract;
using Data.Abstract;
using Data.Concrete.EfCore;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete
{
    public class CartManager : ICartService
    {
        private readonly IUnitOfWork unitOfWork;
        public CartManager(IUnitOfWork _unitOfWork)
        {
            unitOfWork = _unitOfWork;
        }
        public void InitializeCart(string userId)
        {
            unitOfWork.Carts.Create(new Cart() { UserId = userId});
            unitOfWork.Save();
        }
        public void AddToCart(string userId, int productId, int quantity)
        {
            var cart = GetCartByUserId(userId);
            if(cart != null)
            {
                //add the product to the cart, or increase its quantity if it is already there
                var index = cart.CartItems.FindIndex(i=>i.ProductId==productId);
                if(index<0)
                {
                    cart.CartItems.Add(new CartItem()
                    {
                        ProductId = productId,
                        Quantity = quantity,
                        Cart = cart
                    });
                }
                else
                {
                    cart.CartItems[index].Quantity += quantity;
                }

                unitOfWork.Carts.Update(cart);
                unitOfWork.Save();
            }
        }
        public void DeleteFromCart(string userId, int productId)
        {
            var cart = GetCartByUserId(userId);
            if (cart != null)
            {
                unitOfWork.Carts.DeleteFromCart(cart.CartId, productId);
            }
        }
        public Cart GetCartByUserId(string userId)
        {
            return unitOfWork.Carts.GetByUserId(userId);
        }

        public void ClearCart(int cartId)
        {
            unitOfWork.Carts.ClearCart(cartId);
        }
    }
}
