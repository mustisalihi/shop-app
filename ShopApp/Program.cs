using Business.Abstract;
using Business.Concrete;
using Data.Abstract;
using Data.Concrete.EfCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShopApp.EmailServices;
using ShopApp.Extentions;
using ShopApp.Identity;
using AppContext = ShopApp.Identity.AppContext; //to remove the ambiguity.

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;


//not to add a Required attribute to non-nullable reference types.
builder.Services.AddControllersWithViews(options => options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);

builder.Services.AddDbContext<AppContext>(options => options.UseSqlServer(config.GetConnectionString("MsSQLConnection")));
builder.Services.AddDbContext<ShopContext>(options => options.UseSqlServer(config.GetConnectionString("MsSQLConnection")));

builder.Services.AddIdentity<User, IdentityRole>().AddEntityFrameworkStores<AppContext>().AddDefaultTokenProviders();

builder.Services.Configure<IdentityOptions>(options =>
{   //Password rules
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = true;
    //Lockout rules
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.AllowedForNewUsers = true;
    //User rules
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedEmail = true;
    options.SignIn.RequireConfirmedPhoneNumber = false;
});
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/account/login";
    options.LogoutPath = "/account/logout";
    options.AccessDeniedPath = "/account/accessdenied";
    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromHours(1);
    options.Cookie = new CookieBuilder
    {
        HttpOnly = true,
        Name = ".ShopApp.Security.Cookie"
    };
});


builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IProductService, ProductManager>();
builder.Services.AddScoped<ICategoryService, CategoryManager>();
builder.Services.AddScoped<ICartService, CartManager>();
builder.Services.AddScoped<IOrderService, OrderManager>();

builder.Services.AddScoped<IEmailSender, SMTPEmailSender>(i=> new SMTPEmailSender
(
    config["EmailSender:Host"],
    config.GetValue<int>("EmailSender:Port"),
    config.GetValue<bool>("EmailSender:EnableSSL"),
    config["EmailSender:Username"],
    config["EmailSender:Password"]
));

var app = builder.Build();

// Create/update the databases first, so the seed below can use them
app.MigrateDatabase();

using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var cartService = scope.ServiceProvider.GetRequiredService<ICartService>();
    var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
    SeedIdentity.Seed(userManager, roleManager, cartService, configuration).Wait();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.MapControllerRoute("search", "search", new { controller = "Shop", action = "Search" });

app.MapControllerRoute("products", "products/{category?}", new { controller = "Shop", action = "List" });
app.MapControllerRoute("adminproducts", "admin/products", new { controller = "Admin", action = "ProductList" });
app.MapControllerRoute("admincreateproduct", "admin/products/create", new { controller = "Admin", action = "CreateProduct" });
app.MapControllerRoute("admineditproduct", "admin/products/edit/{id?}", new { controller = "Admin", action = "EditProduct" });
app.MapControllerRoute("checkout", "checkout", new { controller = "Cart", action = "Checkout" });
app.MapControllerRoute("productdetails", "{url}", new { controller = "Shop", action = "Details" });

app.MapControllerRoute("admincategories", "admin/categories", new { controller = "Admin", action = "CategoryList" });
app.MapControllerRoute("admincreatecategory", "admin/categories/create", new { controller = "Admin", action = "CreateCategory" });
app.MapControllerRoute("admineditcategory", "admin/categories/edit/{id?}", new { controller = "Admin", action = "EditCategory" });

app.MapControllerRoute("role", "role/list", new { controller = "Role", action = "RoleList" });
app.MapControllerRoute("rolecreate", "role/create", new { controller = "Role", action = "RoleCreate" });
app.MapControllerRoute("roleedit", "role/edit/{id?}", new { controller = "Role", action = "RoleEdit" });

app.MapControllerRoute("user", "user/list", new { controller = "User", action = "UserList" });
app.MapControllerRoute("usercreate", "user/create", new { controller = "User", action = "UserCreate" });
app.MapControllerRoute("useredit", "user/edit/{id?}", new { controller = "User", action = "UserEdit" });

app.MapControllerRoute("cart", "cart", new { controller = "Cart", action = "Index" });

app.Run();
