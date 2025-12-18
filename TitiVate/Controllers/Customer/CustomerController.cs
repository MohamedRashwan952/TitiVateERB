
using DinkToPdf;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Drawing.Printing;
using TitiVat.Data;
using TitiVat.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace TitiVat.Controllers
{
    public class CustomerController : Controller
    {
        private readonly TitiVateContext _context;
        private readonly ILogChangeService _logService;
        private readonly IRazorViewEngine _viewEngine;
        public CustomerController(TitiVateContext context, ILogChangeService logService, IRazorViewEngine viewEngine)
        {
            _context = context;
            _logService = logService;
            _viewEngine = viewEngine;
        }
        public async Task<IActionResult> Index(string searchTerm, int page = 1)
        {
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName,"0",User?.Identity?.Name,"View " + ControllerContext.ActionDescriptor.ControllerName + " Data",ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            const int pageSize = 1;

            if (page < 1)
                page = 1;

            var query = _context.Customers
                .Include(c => c.GenderDB)
                .Include(c => c.MaritalStatusDB)
                .Include(c => c.LanguageDB)
                .Include(c => c.LivesInDB)
                .Include(c => c.CustomerTypeDB)
                .Include(c => c.SourceDB)
                .Include(c => c.CustomerStatusDB)
                .Include(c => c.PriorityDB)
                .Include(c => c.RiskLevelDB)
                .Include(c => c.SegmentDB)
                .Include(c => c.CurrencyDB)
                .Include(c => c.PaymentMethodDB)
                .Include(c => c.ProfileDB)
                .Include(c => c.ProfileDBAM)
                .Include(c => c.CountryDB)
                .Include(c => c.CityDB)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(p =>
                    p.Mobile.Contains(searchTerm) ||
                    p.Phone.Contains(searchTerm) ||
                    p.SecondaryPhone.Contains(searchTerm) ||
                    p.PrimaryEmail.Contains(searchTerm) ||
                    p.SecondaryEmail.Contains(searchTerm) ||
                    p.Code.Contains(searchTerm) ||
                    p.Name.Contains(searchTerm) ||
                    p.EName.Contains(searchTerm) ||
                    p.NationalID.Contains(searchTerm));
            }

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var customer = await query
                .OrderBy(p => p.ID)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .FirstOrDefaultAsync();

            var attachments = await _context.CustomerAttachments.Include(c => c.CustomerDB).ToListAsync();
            var payments = await _context.ZPayment.Include(p => p.AccountDB).Include(p => p.InstallmentDB).ToListAsync();
            var installments = await _context.ZInstallment.Include(i => i.AccountDB).ToListAsync();
            var accounts = await _context.ZAccount.Include(a => a.CustomerDB).Include(a => a.AccountStatusDB).Include(a=> a.AccountTypeDB).ToListAsync();
            var ticketHistory = await _context.SupportTicketHistory.Include(s => s.SupportTicketDB).ToListAsync();
            var tickets = await _context.SupportTicket.Include(t => t.CustomerDB).Include(t => t.TicketsStatusDB).ToListAsync();

            var vm = new CustomerDetailsViewModel
            {
                Customer = customer, // عميل واحد فقط
                Attachments = attachments,
                Accounts = accounts,
                Installments = installments,
                Payments = payments,
                Tickets = tickets,
                TicketHistory = ticketHistory,
                CurrentPage = page,
                TotalPages = totalPages
            };

            return View(vm);
        }

        public IActionResult Account()
        {
            var model = new AccountInstallmentViewModel
            {
                Accounts = _context.ZAccount
                            .Include(a => a.AccountTypeDB)
                            .Include(a => a.AccountStatusDB)
                            .Include(a => a.CustomerDB)
                            .ToList()
            };
            return View(model);
        }

        // AJAX: جلب الأقساط الحالية لحساب معين
        public IActionResult GetInstallments(int accountId)
        {
            var installments = _context.ZInstallment
                .Include(i => i.InstallmentsStatusDB) // ربط جدول الحالة
                .Where(i => i.AccountID == accountId)
                .OrderBy(i => i.InstallmentNumber)
                .ToList();

            return PartialView("_InstallmentsPartial", installments);
        }

        // AJAX: ملء الأقساط عبر SP
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult FillInstallmentsAjax([FromBody] FillInstallmentModel model)
        {
            if (model.AccountId == 0 || model.InstallmentValue <= 0)
                return Json(new { success = false, message = "Invalid account or installment value." });

            // استدعاء SP مع الباراميترات الجديدة
            var sql = "EXEC SysFillInstallments @AccountID, @InstallmentValue, @StartDate, @IntervalMonths";
            var parameters = new[]
            {
                new SqlParameter("@AccountID", model.AccountId),
                new SqlParameter("@InstallmentValue", model.InstallmentValue),
                new SqlParameter("@StartDate", model.StartDate),
                new SqlParameter("@IntervalMonths", model.IntervalMonths)
            };
            _context.Database.ExecuteSqlRaw(sql, parameters);

            var installments = _context.ZInstallment.Include(i => i.InstallmentsStatusDB)
                                .Where(i => i.AccountID == model.AccountId)
                                .OrderBy(i => i.InstallmentNumber)
                                .ToList();

            return PartialView("_InstallmentsPartial", installments);
        }
        // AJAX: حفظ التعديلات على عدة أقساط
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateMultipleInstallments([FromBody] UpdateMultipleInstallmentsModel model)
        {
            if (model == null || model.updates == null || !model.updates.Any())
                return Json(new { success = false, message = "No updates provided." });

            foreach (var u in model.updates)
            {
                var installment = _context.ZInstallment.FirstOrDefault(i => i.ID == u.id);
                if (installment != null && u.amount > 0)
                {
                    installment.Amount = u.amount;
                    if (DateTime.TryParse(u.dueDate, out DateTime newDue))
                        installment.DueDate = newDue;
                }
            }

            _context.SaveChanges();
            return Json(new { success = true, accountId = model.accountId });
        }
        public IActionResult Payment()
        {
            // جلب جميع العملاء مع الحسابات والأقساط وحالة الأقساط
            var customers = _context.Customers
                .Include(c => c.Accounts)
                    .ThenInclude(a => a.ZInstallments)
                        .ThenInclude(i => i.InstallmentsStatusDB)
                .ToList();

            // تصفية الأقساط
            foreach (var customer in customers)
            {
                foreach (var account in customer.Accounts)
                {
                    account.ZInstallments = account.ZInstallments
                        .Where(i => i.InstallmentsStatus == 1 && i.RemainingAmount > 0)
                        .ToList();
                }

                // تصفية الحسابات التي ليس لديها أقساط متبقية
                customer.Accounts = customer.Accounts
                    .Where(a => a.ZInstallments.Any())
                    .ToList();
            }

            // تصفية العملاء الذين ليس لديهم حسابات
            customers = customers.Where(c => c.Accounts.Any()).ToList();

            // جلب طرق الدفع
            ViewBag.PaymentMethods = new SelectList(_context.ZPaymentMethod.ToList(), "ID", "EDes");

            return View(customers);
        }
        public IActionResult Invoice(string fileName)
        {
            ViewBag.FileName = fileName; // تمرير اسم الملف للـ View
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MakePayment(int AccountID, int InstallmentID, decimal Amount, int? PaymentMethodId, string? Notes)
        {
            try
            {
                // تنفيذ Stored Procedure للدفع
                _context.Database.ExecuteSqlRaw(
                    "EXEC SysPayInstallment @AccountID={0}, @InstallmentID={1}, @Amount={2}, @PaymentMethod={3}, @Notes={4}",
                    AccountID,
                    InstallmentID,
                    Amount,
                    PaymentMethodId.HasValue ? PaymentMethodId.Value : (object)DBNull.Value,
                    string.IsNullOrEmpty(Notes) ? null : Notes
                );

                // جلب القسط بعد الدفع
                var installment = _context.ZInstallment
                    .Include(i => i.AccountDB)
                        .ThenInclude(a => a.CustomerDB)
                    .FirstOrDefault(i => i.ID == InstallmentID);

                if (installment == null)
                {
                    TempData["Error"] = "القسط المدفوع غير موجود لإنشاء الفاتورة.";
                    return RedirectToAction("Payment");
                }

                // جلب بيانات الشركة
                var company = _context.wSysSettings.FirstOrDefault();

                // إنشاء اسم ملف PDF
                string pdfFileName = $"Invoice_Installment_{InstallmentID}.pdf";
                string invoicesFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Invoices");
                if (!Directory.Exists(invoicesFolder))
                    Directory.CreateDirectory(invoicesFolder);

                string pdfPath = Path.Combine(invoicesFolder, pdfFileName);

                // توليد HTML الفاتورة
                string htmlContent = RenderRazorViewToString("_InvoiceTemplate", new { Installment = installment, Company = company });

                // تحويل HTML إلى PDF باستخدام DinkToPdf
                var converter = new SynchronizedConverter(new PdfTools());
                var pdfDoc = new HtmlToPdfDocument()
                {
                    GlobalSettings = { PaperSize = DinkToPdf.PaperKind.A5, Orientation = Orientation.Portrait },
                    Objects = {
                new ObjectSettings {
                    HtmlContent = htmlContent,
                    WebSettings = { DefaultEncoding = "utf-8" }
                }
            }
                };
                byte[] pdfBytes = converter.Convert(pdfDoc);
                System.IO.File.WriteAllBytes(pdfPath, pdfBytes);

                // إعادة التوجيه لصفحة فتح الفاتورة
                return RedirectToAction("Invoice", new { fileName = pdfFileName });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"خطأ: {ex.Message}";
                return RedirectToAction("Payment");
            }
        }
        private string RenderRazorViewToString(string viewName, object model)
        {
            ViewData.Model = model;
            using (var sw = new StringWriter())
            {
                var viewResult = _viewEngine.FindView(ControllerContext, viewName, false);
                var viewContext = new ViewContext(
                    ControllerContext,
                    viewResult.View,
                    ViewData,
                    TempData,
                    sw,
                    new HtmlHelperOptions()
                );
                viewResult.View.RenderAsync(viewContext).Wait();
                return sw.GetStringBuilder().ToString();
            }
        }



        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public IActionResult MakePayment(int AccountID, int InstallmentID, decimal Amount, int? PaymentMethodId, string? Notes)
        //{
        //    try
        //    {
        //        _context.Database.ExecuteSqlRaw(
        //            "EXEC SysPayInstallment @AccountID={0}, @InstallmentID={1}, @Amount={2}, @PaymentMethod={3}, @Notes={4}",
        //            AccountID,
        //            InstallmentID,
        //            Amount,
        //            PaymentMethodId.HasValue ? PaymentMethodId.Value : (object)DBNull.Value,
        //            string.IsNullOrEmpty(Notes) ? null : Notes
        //        );

        //        TempData["Success"] = "تم تسجيل الدفعة بنجاح ✅";
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["Error"] = $"خطأ: {ex.Message}";
        //    }

        //    return RedirectToAction("Payment");
        //}





    }
}

