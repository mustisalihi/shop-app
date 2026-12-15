using Business.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ShopApp.Identity;

namespace ShopApp.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IOrderService orderService;
        private readonly UserManager<User> userManager;
        public OrderController(IOrderService _orderService, UserManager<User> _userManager)
        {
            orderService = _orderService;
            userManager = _userManager;
        }
        [Route("orders")]
        public IActionResult List()
        {
            var orders = orderService.GetOrders(userManager.GetUserId(User));
            return View(orders);
        }
    }
}
