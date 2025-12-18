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
    public class ProjectsController : Controller
    {
        private readonly TitiVateContext _context;
        private readonly ILogChangeService _logService;
        public ProjectsController(TitiVateContext context, ILogChangeService logService)
        {
            _context = context;
            _logService = logService;
        }

        public IActionResult Index()
        {
            //Log screen opening in WLog Change
             _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var data = _context.ZProjects
                .Include(p => p.LocationDB)
                .Include(p => p.DevComDB)
                .ToList();

            return View(data);
        }

        public IActionResult GetForm(int? id)
        {
            //Log screen opening in WLog Change
             _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);


            var model = id == null ? new Projects() : _context.ZProjects.Find(id);
            ViewBag.Locations = _context.ZLocation.ToList();
            ViewBag.Developers = _context.ZDeveloperCompany.ToList();
            return PartialView("_Form", model);
        }

        [HttpPost]
        public IActionResult SaveAsync(Projects model)
        {
            //Log screen opening in WLog Change
             _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (model.ID == 0)
            {

                model.CreateDate = DateTime.Now;
                model.LastUpdate = DateTime.Now;

                _context.ZProjects.Add(model);
                _context.SaveChanges();

                 _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn {0}", "ZProjects");

            }
            else
            {

                var old = _context.ZPhases.AsNoTracking().FirstOrDefault(a => a.ID == model.ID);
                model.LastUpdate = DateTime.Now;

                _context.ZProjects.Update(model);
                _context.SaveChanges();

                var idParam = new SqlParameter("@tablename", "ZProjects");
                _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn @tablename", idParam);

            }
            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            //Log screen opening in WLog Change
             _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var item = _context.ZProjects.Find(id);
            if (item != null)
            {
                _context.ZProjects.Remove(item);
                _context.SaveChanges();
            }
            return Json(new { success = true });
        }

    }
}
