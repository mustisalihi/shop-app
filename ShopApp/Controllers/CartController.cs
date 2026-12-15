using Business.Abstract;
using Iyzipay;
using Iyzipay.Model;
using Iyzipay.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ShopApp.Extentions;
using ShopApp.Identity;
using ShopApp.Models;
using System.Globalization;
using System.Net;
using System.Net.Sockets;

namespace ShopApp.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ICartService cartService;
        private readonly UserManager<User> userManager;
        private readonly IOrderService OrderService;
        private readonly IConfiguration configuration;
        public CartController(ICartService _cartService, UserManager<User> _userManager, IOrderService _orderService, IConfiguration _configuration)
        {
            cartService = _cartService;
            userManager = _userManager;
            OrderService = _orderService;
            configuration = _configuration;
        }
        public IActionResult Index()
        {
            var cart = cartService.GetCartByUserId(userManager.GetUserId(User));
            return View(GetCartModel(cart));
        }
        [HttpPost]
        public IActionResult AddToCart(int productId, int quantity)
        {
            var userId = userManager.GetUserId(User);
            cartService.AddToCart(userId, productId, quantity);

            return Redirect("Index");
        }
        [HttpPost]
        public IActionResult DeleteFromCart(int productId)
        {
            var userId = userManager.GetUserId(User);
            cartService.DeleteFromCart(userId, productId);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Checkout()
        {
            var cart = cartService.GetCartByUserId(userManager.GetUserId(User));
            if (cart == null || cart.CartItems.Count == 0)
                return RedirectToAction("Index");

            var user = await userManager.GetUserAsync(User);
            return ShowCheckout(new OrderModel
            {
                Firstname = user.FirstName,
                Lastname = user.LastName,
                Email = user.Email,
                CartModel = GetCartModel(cart)
            });
        }
        [HttpPost]
        public async Task<IActionResult> Checkout(OrderModel model)
        {
            var userId = userManager.GetUserId(User);
            var cart = cartService.GetCartByUserId(userId);
            if (cart == null || cart.CartItems.Count == 0)
                return RedirectToAction("Index");

            model.CartModel = GetCartModel(cart); //prices always come from the database, never from the form
            if (!ModelState.IsValid)
                return ShowCheckout(model);

            //save the order first as waiting, then update it with the result of the payment
            var order = new Entity.Order()
            {
                OrderNumber = RandomGenerator.RandomAlphanumeric(9),
                OrderDate = DateTime.Now,
                UserId = userId,
                Firstname = model.Firstname,
                Lastname = model.Lastname,
                Address = model.Address,
                City = model.City,
                Phone = model.Phone,
                Email = model.Email,
                Note = "",
                OrderState = Entity.EnumOrderState.waiting,
                OrderItems = model.CartModel.CartItems.Select(i => new Entity.OrderItem()
                {
                    ProductId = i.ProductId,
                    Price = i.Price,
                    Quantity = i.Quantity
                }).ToList()
            };
            OrderService.Create(order);

            Options options = new()
            {
                ApiKey = configuration["Iyzipay:ApiKey"],
                SecretKey = configuration["Iyzipay:SecretKey"],
                BaseUrl = configuration["Iyzipay:BaseUrl"]
            };

            Payment payment = null;
            try
            {
                payment = await Payment.Create(BuildPaymentRequest(order, model), options);
            }
            catch (Exception) { } //the payment service could not be reached

            if (payment?.Status == "success")
            {
                OrderService.UpdateOrderState(order.OrderId, Entity.EnumOrderState.completed);
                ClearCart(cart.CartId);
                return RedirectToAction("Success", new { orderNumber = order.OrderNumber });
            }

            OrderService.UpdateOrderState(order.OrderId, Entity.EnumOrderState.unpaid);
            ModelState.AddModelError("", payment?.ErrorMessage ?? "The payment service could not be reached. Please try again later.");
            return ShowCheckout(model);
        }
        public IActionResult Success(string orderNumber)
        {
            return View(model: orderNumber);
        }

        private IActionResult ShowCheckout(OrderModel model)
        {
            //the card number and the CVC are never sent back to the browser
            model.CardNumber = null;
            model.Cvc = null;
            foreach (var key in new[] { nameof(OrderModel.CardNumber), nameof(OrderModel.Cvc) })
            {
                if (ModelState.TryGetValue(key, out var entry))
                {
                    entry.RawValue = null;
                    entry.AttemptedValue = null;
                }
            }
            ViewBag.IsSandbox = configuration["Iyzipay:BaseUrl"]?.Contains("sandbox") == true;
            return View("Checkout", model);
        }

        private CartModel GetCartModel(Entity.Cart cart)
        {
            return new CartModel()
            {
                CartId = cart.CartId,
                CartItems = cart.CartItems.Select(i => new CartItemModel()
                {
                    CartItemId = i.CartItemId,
                    ProductId = i.ProductId,
                    Name = i.Product.Name,
                    Price = (double)i.Product.Price,
                    ImageUrl = i.Product.ImageUrl,
                    Quantity = i.Quantity
                }).ToList()
            };
        }

        private CreatePaymentRequest BuildPaymentRequest(Entity.Order order, OrderModel model)
        {
            //Iyzipay checks that the basket items add up to the price, so every line is rounded first
            List<BasketItem> basketItems = new();
            decimal total = 0;
            foreach (var item in model.CartModel.CartItems)
            {
                decimal lineTotal = Math.Round((decimal)item.Price * item.Quantity, 2);
                total += lineTotal;
                basketItems.Add(new BasketItem()
                {
                    Id = item.ProductId.ToString(),
                    Name = item.Name,
                    Category1 = "General", //Iyzipay needs a category, the shop products do not have a single one
                    ItemType = BasketItemType.PHYSICAL.ToString(),
                    Price = lineTotal.ToString("0.00", CultureInfo.InvariantCulture)
                });
            }
            string price = total.ToString("0.00", CultureInfo.InvariantCulture);

            Address address = new()
            {
                ContactName = model.Firstname + " " + model.Lastname,
                City = model.City,
                Country = "Turkey",
                Description = model.Address
            };

            return new CreatePaymentRequest()
            {
                Locale = Locale.EN.ToString(),
                ConversationId = order.OrderNumber,
                BasketId = order.OrderId.ToString(),
                Price = price,
                PaidPrice = price,
                Currency = Currency.TRY.ToString(),
                Installment = 1,
                PaymentChannel = PaymentChannel.WEB.ToString(),
                PaymentGroup = PaymentGroup.PRODUCT.ToString(),
                PaymentCard = new PaymentCard()
                {
                    CardHolderName = model.CardHolderName,
                    CardNumber = new string(model.CardNumber.Where(char.IsDigit).ToArray()),
                    ExpireMonth = model.ExpirationMonth.PadLeft(2, '0'),
                    ExpireYear = model.ExpirationYear,
                    Cvc = model.Cvc,
                    RegisterCard = 0 //the card is not saved
                },
                Buyer = new Buyer()
                {
                    Id = order.UserId,
                    Name = model.Firstname,
                    Surname = model.Lastname,
                    GsmNumber = model.Phone.Replace(" ", ""),
                    Email = model.Email,
                    IdentityNumber = "74300864791", //test value from the Iyzipay documentation; a real shop has to ask the buyer for it
                    RegistrationAddress = model.Address,
                    Ip = GetClientIp(),
                    City = model.City,
                    Country = "Turkey"
                },
                ShippingAddress = address,
                BillingAddress = address,
                BasketItems = basketItems
            };
        }

        private string GetClientIp()
        {
            var ip = HttpContext.Connection.RemoteIpAddress;
            if (ip != null && ip.IsIPv4MappedToIPv6)
                ip = ip.MapToIPv4();
            if (ip == null || ip.AddressFamily != AddressFamily.InterNetwork || IPAddress.IsLoopback(ip))
                return "85.34.78.112"; //sample public IP, used when the app runs on localhost
            return ip.ToString();
        }

        private void ClearCart(int cartId)
        {
            cartService.ClearCart(cartId);
        }
    }
}
