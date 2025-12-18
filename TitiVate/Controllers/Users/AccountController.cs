using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text;
using TitiVat.Data;
using TitiVat.Entities;
using TitiVat.Models;
using System.Security.Cryptography;

public class AccountController : Controller
{
    private readonly TitiVateContext _context;

    public AccountController(TitiVateContext context)
    {
        _context = context;
    }

    // شاشة تسجيل الدخول
    [HttpGet]
    public IActionResult Login() => View(new LoginViweModel());

    [HttpPost]
    public async Task<IActionResult> Login(LoginViweModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await _context.WSysUs
            .Include(u => u.ProfileDB)
            .FirstOrDefaultAsync(u => (u.Email == model.EmailOrUserName || u.UserName == model.EmailOrUserName) && u.Active);

        if (user == null)
        {
            ModelState.AddModelError("", "Incorrect username/email or password");
            return View(model);
        }

        var hasher = new PasswordHasher<WSysUs>();
        var result = hasher.VerifyHashedPassword(user, user.Passsword, model.Passsword);

        if (result == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("", "Incorrect username/email or password");
            return View(model);
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.ID.ToString()),
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim("EmpID", user.EmpID.ToString()),
            new Claim(ClaimTypes.Email, user.Email)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = model.RememberMe });
        // ================== Log ==================
        var logService = HttpContext.RequestServices.GetRequiredService<ILogChangeService>();
        string sessionId = Guid.NewGuid().ToString();
        HttpContext.Session.SetString("SessionID", sessionId);
        
        await logService.LogLoginAsync(user.UserName, user.ID.ToString(),
            HttpContext.Connection.RemoteIpAddress?.ToString(),
            Request.Headers["User-Agent"].ToString(), "", "", "", sessionId);
        return RedirectToAction("Profile", "Account");
    }
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        var logService = HttpContext.RequestServices.GetRequiredService<ILogChangeService>();
        string sessionId = HttpContext.Session.GetString("SessionID") ?? "";

        await logService.LogLogoutAsync(sessionId);
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }
    [HttpGet]
    public IActionResult RegistrationNewEmp()
    {
        ViewBag.EmployeeList = new SelectList(_context.Profile.Where(p => !_context.WSysUs.Any(u => u.EmpID == p.ID))
            .Select(p => new { p.ID, DisplayName = $"{p.ID} - {p.EName}" }), "ID", "DisplayName");

        return View(new RegistrationViweModel());
    }

    [HttpPost]
    public async Task<IActionResult> RegistrationNewEmp(RegistrationViweModel model)
    {
        if (_context.WSysUs.Any(u => u.EmpID == model.EmpID))
        {
            ModelState.AddModelError("", "This employee already has an account.");
        }

        if (_context.WSysUs.Any(u => u.UserName == model.UserName))
        {
            ModelState.AddModelError("UserName", "Username already exists.");
        }

        if (!ModelState.IsValid) return View(model);

        var user = new WSysUs
        {
            EmpID = model.EmpID,
            UserName = model.UserName,
            Active = model.Active,
            CreateDate = DateTime.Now,
            LastUpdate = DateTime.Now
        };

        var hasher = new PasswordHasher<WSysUs>();
        user.Passsword = hasher.HashPassword(user, model.Passsword);

        // جلب البريد من Profile
        var profile = await _context.Profile.FirstOrDefaultAsync(p => p.ID == model.EmpID);
        if (profile != null)
            user.Email = profile.Email;

        _context.WSysUs.Add(user);
        await _context.SaveChangesAsync();

        TempData["Message"] = "User registered successfully";
        return RedirectToAction("RegistrationNewEmp");
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Index()
    {
        var data = await _context.WSysUs.ToListAsync();

        ViewData["Total"] = "Total No.Employees :";
        ViewData["No.Total"] = data.Count.ToString();

        ViewData["Inactive"] = "Number Of Inactive :";
        ViewData["No.Inactive"] = data.Count(x => x.Active == false).ToString();

        ViewData["Active"] = "Number Of Active:";
        ViewData["No.Active"] = data.Count(x => x.Active == true).ToString();


        return View(data); // ✅ كده تمام مع الـ View القديمة
    }

    [HttpGet]
    public async Task<IActionResult> Profile(int id)
    {

        // جلب EmpID من الـ Claims
        var empIdClaim = User.FindFirst("EmpID")?.Value;

        if (string.IsNullOrEmpty(empIdClaim) || !int.TryParse(empIdClaim, out int empId))
        {
            return RedirectToAction("Login", "Account");
        }

        // جلب بيانات الموظف من قاعدة البيانات
        var user = await _context.WSysUs
            .Include(u => u.ProfileDB)  // إذا عندك جدول Profile مرتبط
            .FirstOrDefaultAsync(u => u.EmpID == empId);

        if (user == null)
        {
            return NotFound();
        }

        return View("Profile", user); // إرسال البيانات للـ Razor الخاصة بالملف
    }


    [Authorize]
    [HttpGet]
    public async Task<IActionResult> ResetPassword()
    {
        // جلب EmpID من Claims
        var empIdClaim = User.FindFirst("EmpID")?.Value;
        if (string.IsNullOrEmpty(empIdClaim) || !int.TryParse(empIdClaim, out int empId))
            return Unauthorized();

        // جلب المستخدم
        var user = await _context.WSysUs.FindAsync(empId);
        if (user == null)
            return NotFound();

        return View(user); // ارسال بيانات المستخدم للـ Razor
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(string OldPassword, string NewPassword, string ConfirmPassword)
    {
        var empIdClaim = User.FindFirst("EmpID")?.Value;
        if (string.IsNullOrEmpty(empIdClaim) || !int.TryParse(empIdClaim, out int empId))
            return Unauthorized();

        var user = await _context.WSysUs
              .Include(u => u.ProfileDB)
              .FirstOrDefaultAsync(u => u.EmpID == empId);

        if (user == null)
        {
            TempData["ChangePasswordError"] = "User not found.";
            return RedirectToAction("Profile", "Account");
        }

        var hasher = new PasswordHasher<WSysUs>();

        // تحقق من كلمة المرور القديمة
        var result = hasher.VerifyHashedPassword(user, user.Passsword, OldPassword);
        if (result == PasswordVerificationResult.Failed)
        {
            TempData["ChangePasswordError"] = "Old password is incorrect.";
            return RedirectToAction("Profile", "Account");
        }

        // تحقق من مطابقة كلمة المرور الجديدة
        if (NewPassword != ConfirmPassword)
        {
            TempData["ChangePasswordError"] = "Passwords do not match.";
            return RedirectToAction("Profile", "Account");
        }

        // حفظ كلمة المرور الجديدة مشفرة
        user.Passsword = hasher.HashPassword(user, NewPassword);
        _context.Update(user);
        await _context.SaveChangesAsync();
        // ================== Log Change ==================
        var logService = HttpContext.RequestServices.GetRequiredService<ILogChangeService>();
        await logService.LogChangesAsync(
            oldData: new { Passsword = "*****" },
            newData: new { Passsword = "*****" },
            tableName: "WSysUs",
            keyValue: user.EmpID.ToString(),
            userName: user.UserName,
            actionType: "PasswordChange"
        );
        TempData["ChangePasswordSuccess"] = "Password changed successfully.";
        return RedirectToAction("Profile", "Account");
    }


}

































//using MailKit.Net.Smtp;
//using MailKit.Security;
//using Microsoft.AspNetCore.Authentication;
//using Microsoft.AspNetCore.Authentication.Cookies;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Options;
//using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
//using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
//using MimeKit;
//using Org.BouncyCastle.Utilities.Net;
//using System.Net;
//using System.Net.Mail;
//using System.Security.Claims;
//using TitiVate.Data;
//using TitiVate.Entities;
//using TitiVate.Models;
//using UAParser;

//using Microsoft.Data.SqlClient;

//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.IdentityModel.Tokens;


//namespace TitiVate.Controllers
//{

//    public class AccountController : Controller
//    {
//        private readonly TitiVateContext _context;
//        private readonly IEmailService _emailService;
//        private readonly EmailSettings _emailSettings;
//        private readonly ILogger<AccountController> _logger;
//        private readonly ILogChangeService _logService;
//        public AccountController(TitiVateContext context, IEmailService emailService, IOptions<EmailSettings> emailSettings , ILogger<AccountController> logger, ILogChangeService logService)
//        {
//            _context = context;
//            _logger = logger;
//            _emailService = emailService;
//            _emailSettings = emailSettings.Value;
//            _logService = logService;
//        }
//        [HttpGet]
//        public IActionResult ForgotPassword()
//        {
//            return View();
//        }

//        [HttpPost]
//        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
//        {
//            if (!ModelState.IsValid)
//                return View(model);

//            try
//            {
//                var user = await _context.WSysUs.FirstOrDefaultAsync(u => u.Email == model.Email);
//                if (user == null)
//                {
//                    // لأسباب أمنية، لا نخبر المستخدم أن البريد غير موجود
//                    return RedirectToAction("ForgotPasswordConfirmation");
//                }

//                // Generate reset token
//                var token = Guid.NewGuid().ToString();
//                user.ResetPasswordToken = token;
//                user.ResetPasswordExpiry = DateTime.UtcNow.AddHours(1);
//                _context.Update(user);
//                await _context.SaveChangesAsync();

//                // Get email template
//                var template = await _emailService.GetTemplateAsync("PasswordReset");
//                var resetLink = Url.Action("ResetPassword", "Account",
//                    new { token }, Request.Scheme);

//                // Replace template placeholders
//                var emailBody = template
//                    .Replace("{UserName}", user.UserName)
//                    .Replace("{ResetLink}", resetLink);

//                // Create and send email
//                var email = new EmailMessage
//                {
//                    To = { new EmailAddress { Name = user.UserName, Address = user.Email } },
//                    Subject = "Password Reset Request - TitiVate System",
//                    Body = emailBody
//                };

//                var result = await _emailService.SendEmailAsync(email);

//                // Log email attempt
//                await _emailService.LogEmailAsync(new WEmailLog
//                {
//                    EmailTo = user.Email,
//                    Subject = email.Subject,
//                    Status = result.Success ? "Sent" : "Failed",
//                    ErrorMessage = result.ErrorMessage,
//                    MessageBody = emailBody
//                });

//                if (!result.Success)
//                {
//                    // يمكنك تسجيل الخطأ هنا
//                    _logger.LogError("Failed to send email: {Error}", result.ErrorMessage);
//                }

//                return RedirectToAction("ForgotPasswordConfirmation");
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error in ForgotPassword");
//                // يمكنك إعادة توجيه إلى صفحة الخطأ
//                TempData["ErrorMessage"] = "حدث خطأ أثناء معالجة طلبك. يرجى المحاولة لاحقاً.";
//                return RedirectToAction("ForgotPassword");
//            }
//        }

//        [HttpGet]
//        public IActionResult ForgotPasswordConfirmation()
//        {
//            return View();
//        }



//        private async Task SendEmailAsync(string to, string subject, string body)
//        {
//            var message = new MimeMessage();
//            message.From.Add(new MailboxAddress(_emailSettings.FromName, _emailSettings.FromAddress));
//            message.To.Add(new MailboxAddress("", to));
//            message.Subject = subject;
//            message.Body = new TextPart("html") { Text = body };

//            using var client = new MailKit.Net.Smtp.SmtpClient();
//            await client.ConnectAsync(_emailSettings.SmtpServer, _emailSettings.Port, SecureSocketOptions.StartTls);
//            await client.AuthenticateAsync(_emailSettings.Username, _emailSettings.Password);
//            await client.SendAsync(message);
//            await client.DisconnectAsync(true);
//        }
