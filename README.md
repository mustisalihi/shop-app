# ShopApp

A shop web app built with ASP.NET Core MVC and a three-layer architecture. It runs locally on SQL Server LocalDB. Customers can browse products by category, search, fill a cart and pay with Iyzipay (sandbox). Admins manage products, categories, users and roles.

## Features
- Browse products by category, search and paging
- Product details page
- Shopping cart with item badge, add to cart from the product list and details pages
- Checkout with card payment through the Iyzipay sandbox (test cards only)
- My Orders page with payment status
- Register, login, email confirmation and password reset (ASP.NET Core Identity)
- Account page to update the profile and change the password
- Admin area: products (with image upload), categories, users and roles

## Tech stack
- ASP.NET Core MVC with Razor views
- Entity Framework Core and SQL Server (LocalDB)
- ASP.NET Core Identity
- Iyzipay payment API
- Bootstrap 5, jQuery and CKEditor 5

## Project structure
| Project | Purpose |
|---|---|
| `Entity` | Entity classes |
| `Data` | EF Core context, repositories, unit of work, migrations |
| `Business` | Business logic and validation |
| `ShopApp` | MVC web app: controllers, views, Identity, email sending |

## Run it locally
Requirements: the .NET SDK and SQL Server LocalDB (it comes with Visual Studio).

1. In the `ShopApp` folder, copy `appsettings.Example.json` to `appsettings.json`.
2. Fill in your own values: the Iyzipay sandbox keys, the SMTP settings for emails, and the seed users in `Data:Users`. The connection string already points to `(localdb)\MSSQLLocalDB`.
3. Start the app:
   ```
   cd ShopApp
   dotnet run
   ```

The database is created and the migrations are applied automatically on the first start. The roles and users from `appsettings.json` are seeded.

## Try the payment
Checkout uses the Iyzipay sandbox, so no real money is charged. Log in, add a product to the cart and pay with a test card:

| Field | Value |
|---|---|
| Card number | `5528 7900 0000 0008` |
| Expiry | any future date |
| CVC | `123` |

Other test cards, including ones that fail on purpose, are listed in the [iyzico docs](https://docs.iyzico.com/en/add-ons/test-cards). Real cards do not work in the sandbox.

`appsettings.json` is ignored by Git. Never commit real keys or passwords.
