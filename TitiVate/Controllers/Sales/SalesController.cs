using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TitiVat.Data;
using TitiVat.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace TitiVat.Controllers
{
    [Authorize]
    public class SalesController : Controller
    {
        private readonly TitiVateContext _context;
        private readonly ILogChangeService _logService;
        public SalesController(TitiVateContext context, ILogChangeService logService)
        {
            _context = context;
            _logService = logService;
        }

        // GET: Sales
        public IActionResult Index()
        {
            //Log screen opening in WLog Change
             _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var data = _context.Sales
                .Include(b => b.JobSalesDB)
                .Include(b => b.ReportingManagerDB)
                .ToList();
            return View(data);
        }
       

        public IActionResult GetForm(int? id)
        {
            //Log screen opening in WLog Change
             _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var model = id == null ? new Sales() : _context.Sales.Find(id);
            ViewBag.Job = new SelectList(_context.ZJobSales.Where(c => c.Show == true), "ID", "EDes");
            ViewBag.ReportingManager = new SelectList(_context.ZReportingManager.Where(s => s.Show == true), "ID", "EDes");
            return PartialView("_FormSa", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(Sales model)
        {
            if (model.ID == 0)
            {

                model.CreateDate = DateTime.Now;
                model.LastUpdate = DateTime.Now;
                _context.Sales.Add(model);
                _context.SaveChanges();
                _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn {0}", "Sales");

            }
            else
            {

                var old = _context.Sales.AsNoTracking().FirstOrDefault(a => a.ID == model.ID);
                model.CreateDate = old.CreateDate;
                model.LastUpdate = DateTime.Now;
                model.Logo = old.Logo;
                model.CreateDate = old.CreateDate;
                _context.Sales.Update(model);
                _context.SaveChanges();
                var idParam = new SqlParameter("@tablename", "Sales");
                _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn @tablename", idParam);

            }

            return Json(new { success = true });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public IActionResult Delete(int id)
        {
            var item = _context.Sales.Find(id);
            if (item != null)
            {
                _context.Sales.Remove(item);
                _context.SaveChanges();

            }
            return Json(new { success = true });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateLogo(int id, IFormFile SingleFile)
        {
            var model = await _context.Sales.FindAsync(id);
            if (model == null)
                return NotFound();
            // ✅ تحديث الشعار فقط
            if (SingleFile != null && SingleFile.Length > 0)
            {
                using var memoryStream = new MemoryStream();
                await SingleFile.CopyToAsync(memoryStream);
                model.Logo = memoryStream.ToArray();
                model.LastUpdate = DateTime.Now;
                _context.Sales.Update(model);
                await _context.SaveChangesAsync();
                // ✅ استدعاء SP لتحديث الـ default fields
                var idParam = new SqlParameter("@tablename", "Sales");
                await _context.Database.ExecuteSqlRawAsync("EXEC SysDefaultFieldsOn @tablename", idParam);
            }
            return Json(new { success = true });
        }
        private bool SalesExists(int id)
        {
            return _context.Sales.Any(e => e.ID == id);
        }
    }
}
