# Smart Zone

An online store for Apple, Android and Samsung phones, built for IS345 (Web Application Development 2).

- `SmartZone.Web`: the website, ASP.NET Core MVC (.NET 8) with Entity Framework Core on SQL Server.
- `SmartZone.Mobile`: the shopping-cart app, .NET MAUI, reading and writing the same database.

## Running the website

1. In SQL Server, run `SmartZone.Web/SmartZone_Tables.sql`, then `SmartZone.Web/SmartZone_DemoData.sql`.
2. Open `SmartZone.Web/SmartZone.Web.sln` in Visual Studio 2022 and press F5.

The connection string is `DefaultConnection` in `appsettings.json` (LocalDB by default).

Demo accounts: `admin` / `1234` for the admin, `Ali` / `1111` for a customer.

## Team

1. عبداللطيف محمد الساطي
2. عبدالعزيز عبدالله الحجيلي
3. أحمد شيخان الحبشي
4. عامر حمود الجهني
5. فهد محمد العوفي
