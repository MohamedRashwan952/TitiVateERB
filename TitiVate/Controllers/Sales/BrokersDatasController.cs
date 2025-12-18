using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TitiVat.Data;
using TitiVat.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TitiVat.Controllers
{
    [Authorize]
    public class BrokersDatasController : Controller
    {
        private readonly TitiVateContext _context;
        private readonly ILogChangeService _logService;
        public BrokersDatasController(TitiVateContext context, ILogChangeService logService)
        {
            _context = context;
            _logService = logService;
        }


        public IActionResult Index()
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var data = _context.BrokersData.Include(b => b.companyDB).Include(b => b.salesDB).Include(b => b.stautsDB).Include(b => b.CaseLabelDB).Include(b => b.OrientationStatuDB).ToList();
            return View(data);
        }
        // GET: BrokersDatas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (id == null)
            {
                return NotFound();
            }
            var model = await _context.BrokersData.Include(a => a.CaseLabelDB).Include(a => a.OrientationStatuDB).Include(a => a.companyDB).Include(a => a.salesDB).ThenInclude(a => a!.JobSalesDB).Include(a => a.salesDB).ThenInclude(a => a!.ReportingManagerDB).Include(a => a.stautsDB).FirstOrDefaultAsync(a => a.ID == id);
            if (model == null)
            {
                return NotFound();
            }
            return View(model);
        }

        public IActionResult GetFormBR(int? id)
        {
            //Log screen opening in WLog Change
             _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var model = id == null ? new BrokersData() : _context.BrokersData.Find(id);
            ViewBag.CompanyList = new SelectList(_context.ZCompany.Where(c => c.Active == true), "ID", "EDes");
            ViewBag.SalesList = new SelectList(_context.Sales.Where(s => s.Show == true), "ID", "EDes");
            ViewBag.StautsList = new SelectList(_context.ZStauts.Where(s => s.Show == true), "ID", "EDes");
            ViewBag.CaseLabelsList = new SelectList(_context.ZCaseLabel.Where(c => c.Show == true), "ID", "EDes");
            ViewBag.OrientationStatusList = new SelectList(_context.ZOrientationStatuses.Where(o => o.Show == true), "ID", "EDes");
            return PartialView("_FormBR", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(BrokersData model)
        {
            if (model.ID == 0)
            {
                model.CreateDate = DateTime.Now;
                model.LastUpdate = DateTime.Now;
                _context.BrokersData.Add(model);
                _context.SaveChanges();
                var idParam = new SqlParameter("@tablename", "ZActivity");
                _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn @tablename", idParam);

            }
            else
            {
                var old = _context.BrokersData.AsNoTracking().FirstOrDefault(a => a.ID == model.ID);
                model.CreateDate = old.CreateDate;
                model.LastUpdate = DateTime.Now;
                _context.BrokersData.Update(model);
                _context.SaveChanges();
                var idParam = new SqlParameter("@tablename", "ZActivity");
                _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn @tablename", idParam);

            }
            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var item = _context.BrokersData.Find(id);
            if (item != null)
            {
                _context.BrokersData.Remove(item);
                _context.SaveChanges();

            }
            return Json(new { success = true });
        }
        private bool BrokersDataExists(int id)
        {
            return _context.BrokersData.Any(e => e.ID == id);
        }
    }
}
