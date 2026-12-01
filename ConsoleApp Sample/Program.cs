/////۱. کد کامل Program.cs

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Read connection string from configuration
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Connection string not found.");
}

// Configure database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

var app = builder.Build();

// Automatically apply database migrations
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    db.Database.Migrate();
}

// API endpoint
app.MapGet("/", () => "Hello World");

app.MapGet("/items", async (AppDbContext db) =>
    await db.Items.ToListAsync());

app.Run();

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Item> Items { get; set; }
}

public class Item
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}



///////////////////////۲. فایل appsettings.json
////////////////////در ریشه پروژه این فایل را ایجاد یا اصلاح کن

{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=app.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}


//////////////////////////۳. فایل Dockerfile
/////////فایل Dockerfile را به شکل زیر تنظیم کن:

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY . .
RUN dotnet restore
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "YourProjectName.dll"]

//////////////////////نکته: به‌جای YourProjectName.dll نام واقعی فایل DLL پروژه خودت را قرار بده.

۴. تنظیم Connection String در Docker
برای اینکه بتوانی بدون تغییر کد، دیتابیس را تغییر بدهی، از Environment Variable استفاده کن.

مثلاً:


bash
docker run -d \
  -p 8080:8080 \
  -e ConnectionStrings__DefaultConnection="Data Source=/app/data/app.db" \
  your-image
در دات‌نت علامت __ معادل جداکننده : در تنظیمات است.

۵. بررسی Migration
برای ساخت Migration اولیه، اگر هنوز Migration نداری، اجرا کن:


bash
dotnet ef migrations add InitialCreate
سپس:


bash
dotnet ef database update
در اجرای بعدی برنامه، دستور Database.Migrate() مهاجرت‌های اعمال‌نشده را خودکار اجرا می‌کند.
