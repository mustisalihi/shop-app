using Business.Abstract;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ShopApp.ViewComponents
{
    public class CartCountViewComponent : ViewComponent
    {
        private readonly ICartService _cartService;
        public CartCountViewComponent(ICartService cartService)
        {
            _cartService = cartService;
        }
        public IViewComponentResult Invoke()
        {
            var userId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            var cart = userId == null ? null : _cartService.GetCartByUserId(userId);
            return View(cart == null ? 0 : cart.CartItems.Sum(i => i.Quantity));
        }
    }
}
