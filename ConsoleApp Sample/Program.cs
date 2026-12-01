سری دوم: ASP.NET Core
۸. تفاوت بین Middleware و Filter در ASP.NET Core چیست و هرکدام در چه مواردی کاربرد دارند؟
Middlewareها اجزایی از HTTP Request Pipeline هستند که درخواست و پاسخ را در سطح کلی برنامه پردازش می‌کنند و می‌توانند قبل و بعد از اجرای Middleware بعدی عملیات انجام دهند. اما Filterها در چرخه اجرای MVC و پس از انتخاب Action اجرا می‌شوند و امکان کنترل بخش‌های مختلفی مانند Authorization، Action، Exception و Result را فراهم می‌کنند. برای موارد عمومی مانند احراز هویت، لاگ‌گیری، مدیریت خطا و CORS از Middleware و برای اعتبارسنجی، کنترل و منطق مرتبط با اجرای Actionها از Filter استفاده می‌شود.
۹. Dependency Injection در ASP.NET Core چه مزایایی دارد و چگونه پیاده‌سازی می‌شود؟
Dependency Injection یک الگوی طراحی برای مدیریت وابستگی‌های کلاس‌ها است که باعث کاهش وابستگی مستقیم (Loose Coupling)، افزایش قابلیت تست‌پذیری، نگهداری و توسعه‌پذیری کد می‌شود. در ASP.NET Core این قابلیت به‌صورت Built-in وجود دارد و سرویس‌ها در DI Container ثبت می‌شوند. ثبت سرویس‌ها معمولاً در Program.cs با متدهای AddTransient، AddScoped و AddSingleton انجام می‌شود و سپس از طریق Constructor Injection به کلاس‌های مصرف‌کننده تزریق می‌شوند. در این روش، ایجاد و مدیریت وابستگی‌ها بر عهده Container است.
۱۰. در چه شرایطی باید از IHostedService در ASP.NET Core استفاده کرد؟
از IHostedService زمانی استفاده می‌شود که بخواهیم عملیاتی مستقل از درخواست‌های HTTP و هم‌زمان با طول عمر برنامه اجرا کنیم؛ مانند پردازش صف پیام‌ها، اجرای کارهای زمان‌بندی‌شده، مانیتورینگ یا انجام عملیات پس‌زمینه. این Interface شامل دو متد StartAsync و StopAsync است که به‌ترتیب هنگام شروع و توقف Host اجرا می‌شوند. برای پیاده‌سازی منطق طولانی‌مدت معمولاً از BackgroundService که یک پیاده‌سازی پایه از IHostedService است، استفاده می‌کنیم.
۱۱. تفاوت بین Scoped، Singleton و Transient در سرویس‌های ASP.NET Core چیست و هرکدام چه کاربردی دارند؟
این سه مورد طول عمر سرویس‌ها را در Dependency Injection مشخص می‌کنند. Transient در هر بار درخواست از Container یک نمونه جدید ایجاد می‌کند و برای سرویس‌های سبک و بدون State مناسب است. Scoped در هر Scope، معمولاً در هر HTTP Request، یک نمونه ایجاد می‌کند و برای سرویس‌هایی مانند DbContext مناسب است. Singleton فقط یک نمونه در طول عمر Application ایجاد می‌کند و بین تمام درخواست‌ها مشترک است؛ بنابراین برای سرویس‌های اشتراکی و Thread-Safe مناسب است. نکته مهم این است که نباید یک سرویس Scoped مستقیماً در Singleton تزریق شود، زیرا باعث مشکل در مدیریت طول عمر وابستگی‌ها می‌شود.
۱۲. چگونه می‌توان در ASP.NET Core یک Middleware سفارشی ایجاد و ثبت کرد؟
برای ایجاد Middleware سفارشی می‌توان یک کلاس تعریف کرد که در Constructor یک RequestDelegate دریافت کند و متد InvokeAsync یا Invoke داشته باشد. این متد با دریافت HttpContext درخواست را پردازش می‌کند و با فراخوانی await _next(context) اجرای Middleware بعدی را ادامه می‌دهد. سپس Middleware با استفاده از app.UseMiddleware<CustomMiddleware>() در Program.cs ثبت می‌شود. ترتیب ثبت Middlewareها اهمیت دارد، زیرا درخواست به ترتیب ثبت و پاسخ در مسیر معکوس پردازش می‌شود.

مثال:
public class CustomMiddleware
{
    private readonly RequestDelegate _next;

    public CustomMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Before next middleware

        await _next(context);

        // After next middleware
    }
}


ثبت:
app.UseMiddleware<CustomMiddleware>();


۱۳. در چه مواردی باید از Attribute Routing به جای Conventional Routing در ASP.NET Core استفاده کرد؟
Attribute Routing زمانی مناسب است که بخواهیم مسیر هر Controller یا Action را به‌صورت مستقیم و دقیق با Attributeهایی مانند [Route]، [HttpGet] و [HttpPost] مشخص کنیم. این روش به‌خصوص در Web APIها، طراحی RESTful، تعریف مسیرهای سفارشی و کنترل دقیق HTTP Verbها کاربرد دارد. در مقابل، Conventional Routing مسیرها را بر اساس یک الگوی عمومی و از پیش تعریف‌شده، معمولاً با استفاده از نام Controller و Action، مشخص می‌کند و برای برنامه‌های MVC با ساختار URL منظم مناسب‌تر است.
۱۴. در ASP.NET Core چگونه می‌توان خطاهای عمومی را مدیریت و نمایش سفارشی برای کاربر ایجاد کرد؟
برای مدیریت متمرکز خطاها در ASP.NET Core می‌توان از Middlewareهایی مانند UseExceptionHandler استفاده کرد تا Exceptionهای مدیریت‌نشده در یک نقطه کنترل شوند و پاسخ مناسب به کاربر برگردانده شود. در محیط Development می‌توان از UseDeveloperExceptionPage برای نمایش جزئیات خطا هنگام توسعه استفاده کرد، اما در Production باید از نمایش اطلاعات حساس مانند Stack Trace جلوگیری کرد. همچنین می‌توان با پیاده‌سازی Exception Handling سفارشی و استفاده از ProblemDetails پاسخ استاندارد شامل Status Code، عنوان و توضیح مناسب ارائه داد. برای خطاهای HTTP مانند 404 نیز می‌توان از UseStatusCodePages استفاده کرد.
