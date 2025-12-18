using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using TitiVat.Data;
using TitiVat.Entities;
using TitiVat.Models;
using TitiVat.Service;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// DbContext
builder.Services.AddDbContext<TitiVateContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TitiVateContext")));

// إعدادات الإيميل
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

// Services
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IEmailSettingsService, EmailSettingsService>();
builder.Services.AddScoped<ILogChangeService, LogChangeService>();
builder.Services.AddHttpContextAccessor();

// Authentication & Authorization
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "TitiVateAuth";
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8); // جلسة عمل لمدة 8 ساعات
        options.SlidingExpiration = true; // تجديد المدة تلقائياً مع كل طلب
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });

builder.Services.AddAuthorization();

// Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8); // نفس مدة المصادقة
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.None;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.MaxAge = TimeSpan.FromHours(8);
});

var app = builder.Build();

// Pipeline
//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Home/Error");
//    app.UseHsts();
//}
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Session قبل Authentication
app.UseSession();

// Middleware لتجديد الجلسة تلقائياً - الإصدار المصحح
app.Use(async (context, next) =>
{
    // التحقق من أن المستخدم معتمد وأن Identity ليس null
    if (context.User.Identity?.IsAuthenticated == true)
    {
        try
        {
            var authService = context.RequestServices.GetRequiredService<IAuthenticationService>();
            var result = await authService.AuthenticateAsync(context, CookieAuthenticationDefaults.AuthenticationScheme);

            if (result.Succeeded && result.Properties != null)
            {
                // تجديد الجلسة إذا كانت على وشك الانتهاء
                var expiresUtc = result.Properties.ExpiresUtc;
                if (expiresUtc.HasValue && (expiresUtc.Value - DateTime.UtcNow).TotalMinutes < 5)
                {
                    await authService.SignInAsync(context, CookieAuthenticationDefaults.AuthenticationScheme,
                        result.Principal, result.Properties);
                }
            }
        }
        catch (Exception ex)
        {
            // تسجيل الخطأ دون إيقاف التطبيق
            var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
            logger.LogWarning(ex, "Error renewing session");
        }
    }
    await next();
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();