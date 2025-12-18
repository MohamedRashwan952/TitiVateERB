using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TitiVat.Data;
using TitiVat.Models;

namespace TitiVat.Controllers
{
    [Authorize]
    public class CaseLabelsController : Controller
    {
        private readonly TitiVateContext _context;
        private readonly ILogChangeService _logService;
        public CaseLabelsController(TitiVateContext context, ILogChangeService logService)
        {
            _context = context;
            _logService = logService;
        }
        public IActionResult IndexAsync()
        {
            //Log screen opening in WLog Change
             _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var data = _context.ZCaseLabel.ToList();
            return View(data);
        }

        public IActionResult GetForm(int? id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var model = id == null ? new CaseLabel() : _context.ZCaseLabel.Find(id);
            return PartialView("_Form", model);
        }

        [HttpPost]
        public IActionResult SaveAsync(CaseLabel model)
        {
            if (model.ID == 0)
            {
                model.CreateDate = DateTime.Now;
                model.LastUpdate = DateTime.Now;
                _context.ZCaseLabel.Add(model);
                _context.SaveChanges();
                var idParam = new SqlParameter("@tablename", "ZCaseLabel");
                _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn @tablename", idParam);
            }
            else
            {

                var old = _context.ZCaseLabel.AsNoTracking().FirstOrDefault(a => a.ID == model.ID);
                model.LastUpdate = DateTime.Now;
                model.CreateDate = old.CreateDate;
                _context.ZCaseLabel.Update(model);
                _context.SaveChanges();
                var idParam = new SqlParameter("@tablename", "ZCaseLabel");
                _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn @tablename", idParam);

            }
            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var item = _context.ZCaseLabel.Find(id);
            if (item != null)
            {
                _context.ZCaseLabel.Remove(item);
                _context.SaveChanges();
            }
            return Json(new { success = true });
        }
    }
}
