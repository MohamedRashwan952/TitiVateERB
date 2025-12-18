using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using TitiVat.Data;
using TitiVat.Models;
using TitiVat.Models.inventory;

namespace TitiVat.Controllers.Inventory
{
    [Authorize]
    public class DevCompController : Controller
    {
        private readonly TitiVateContext _context;
        private readonly ILogChangeService _logService;
        public DevCompController(TitiVateContext context, ILogChangeService logService)
        {
            _context = context;
            _logService = logService;
        }
        public IActionResult Index()
        {
            //Log screen opening in WLog Change
             _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var data = _context.ZDeveloperCompany.ToList();
            return View(data);
        }

        public IActionResult GetForm(int? id)
        {
            //Log screen opening in WLog Change
             _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var model = id == null ? new DeveloperCompany() : _context.ZDeveloperCompany.Find(id);

            return PartialView("_Form", model);
        }

        [HttpPost]
        public IActionResult SaveAsync(DeveloperCompany model)
        {
            //Log screen opening in WLog Change
             _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (model.ID == 0)
            {
                model.CreateDate = DateTime.Now;
                model.LastUpdate = DateTime.Now;
                _context.ZDeveloperCompany.Add(model);
                _context.SaveChanges();

                var idParam = new SqlParameter("@tablename", "ZDeveloperCompany");
                _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn @tablename", idParam);

            }
            else
            {
                var old = _context.ZDeveloperCompany.AsNoTracking().FirstOrDefault(a => a.ID == model.ID);
                model.LastUpdate = DateTime.Now;
                model.CreateDate = old.CreateDate;
                _context.ZDeveloperCompany.Update(model);
                _context.SaveChanges();
                var idParam = new SqlParameter("@tablename", "ZDeveloperCompany");
                _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn @tablename", idParam);

            }
            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            //Log screen opening in WLog Change
             _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var item = _context.ZDeveloperCompany.Find(id);
            if (item != null)
            {
                _context.ZDeveloperCompany.Remove(item);
                _context.SaveChanges();

            }
            return Json(new { success = true });
        }
    }
}
