مرضیه این تو خود ریپوی چالش فایل داکر داره

این پروژه یک Minimal API ساده با دات‌نت 10 است که هدف آن ارزیابی قابلیت نصب‌پذیری (Installability) و مدیریت صحیح Docker، Environment Configuration و Migration در پروژه‌های دات‌نت است.

چالش
در پیاده‌سازی فعلی، موارد زیر به‌درستی رعایت نشده است:

اتصال دیتابیس (Connection String) به‌صورت سخت‌کد شده است و قابلیت تغییر از طریق تنظیمات محیطی یا فایل کانفیگ وجود ندارد.
مهاجرت دیتابیس (Migration) به‌صورت خودکار در اجرای اولیه انجام نمی‌شود و ممکن است در محیط جدید اجرا دچار خطا شود.
فایل Docker فاقد تنظیم مناسب محیط اجرا (Environment Configuration) است و ممکن است در برخی محیط‌ها به‌درستی کار نکند.
فایل appsettings.json فاقد بخش ConnectionStrings است.
راهنما (Hint)
بررسی کنید که اتصال به دیتابیس باید از طریق فایل تنظیمات یا متغیر محیطی انجام شود تا قابلیت نصب و اجرا در محیط‌های مختلف به سادگی فراهم شود.
اطمینان حاصل کنید که مهاجرت دیتابیس در شروع برنامه به‌صورت خودکار انجام شود تا نیاز به اجرای دستی دستور migration نباشد.
پیکربندی Docker باید به گونه‌ای باشد که محیط اجرا (Production/Development) و سایر پارامترهای مورد نیاز به‌درستی ست شوند.
ساختار پروژه باید به گونه‌ای باشد که پس از build و اجرا، بدون نیاز به تغییر اضافی، برنامه به‌درستی اجرا شود.
مستندات اولیه
برای اجرای migration خودکار از EF Core باید در ابتدای اجرای برنامه متد Database.Migrate() فراخوانی شود.
برای مدیریت ConnectionString، مقدار آن باید از فایل appsettings.json یا متغیر محیطی خوانده شود.
مطمئن شوید فایل appsettings.json دارای بخش ConnectionStrings است.
در Dockerfile می‌توانید با استفاده از ENV محیط اجرا را مشخص کنید.

//
  using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=app.db"));

var app = builder.Build();

app.MapGet("/", () => "Hello World");

app.Run();

class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<Item> Items { get; set; }
}

class Item
{
    public int Id { get; set; }
    public string Name { get; set; }
}
