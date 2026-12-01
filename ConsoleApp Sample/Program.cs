در ساختار فعلی پروژه، برخی منطق‌های مشترک (مانند معکوس‌کردن رشته و جمع دو عدد) مستقیماً در برنامه اجرایی پیاده‌سازی شده‌اند و به صورت کتابخانه مستقل قابل استفاده مجدد در پروژه‌های دیگر نیستند. هدف این است که با بازطراحی ساختار پروژه، این منطق‌ها به صورت اجزای قابل اشتراک (Shared Library/Component) در یک کتابخانه مجزا قرار گیرند تا بتوان آن‌ها را در پروژه‌های مختلف به راحتی استفاده کرد.

شاخص ارزیابی:
میزان استفاده از اجزای مشترک سیستم در چندین محصول (Shared Library/Component مناسب ایجاد می‌کند.)
راهنمایی
ساختار پروژه را بررسی کنید و منطق‌های مشترک را شناسایی نمایید.
این منطق‌ها را به کلاس‌های مجزا در یک کتابخانه مشترک منتقل کنید.
پروژه اجرایی باید فقط از طریق Reference به کتابخانه مشترک، از این منطق‌ها استفاده کند.
ساختار نهایی باید به گونه‌ای باشد که کتابخانه مشترک به راحتی قابل استفاده مجدد باشد و هیچ منطق مشترکی در پروژه اجرایی باقی نماند.
از استانداردهای نام‌گذاری و ساختار پروژه دات‌نت استفاده کنید.
مستندات اولیه
پروژه شامل یک اپلیکیشن کنسولی (ConsoleApp) و یک کتابخانه کلاس (CommonUtils) است.
برای build و اجرا:
ابتدا دستور dotnet build را در ریشه پروژه اجرا کنید.
سپس با دستور dotnet run --project ConsoleApp برنامه را اجرا نمایید.
نیازی به نصب پکیج اضافی نیست و پروژه فقط به .NET 10 SDK نیاز دارد.

  namespace ConsoleApp;

public class Program
{
    public static void Main(string[] args)
    {
        var input = "Dotnet";
        var reversed = ReverseString(input);
        var sum = Add(3, 5);
        Console.WriteLine($"Reversed: {reversed}");
        Console.WriteLine($"Sum: {sum}");
    }

    static string ReverseString(string input)
    {
        char[] arr = input.ToCharArray();
        Array.Reverse(arr);
        return new string(arr);
    }

    static int Add(int a, int b)
    {
        return a + b;
    }
}
//
یه فولدر به اسم commonutil هست که دوتا فایل C# خالی داخلشه
MathHelper
StringHelper
