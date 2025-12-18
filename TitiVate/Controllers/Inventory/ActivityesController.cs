using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using TitiVat.Data;
using TitiVat.Models;

namespace TitiVat.Controllers
{
    [Authorize]
    public class ActivityesController : Controller
    {
        private readonly TitiVateContext _context;
        private readonly ILogChangeService _logService;

        public ActivityesController(TitiVateContext context, ILogChangeService logService)
        {
            _context = context;
            _logService = logService;
        }

        public async Task<IActionResult> IndexAsync()
        {
            await _logService.LogViewAsyncFull(
                "ZActivity",
                "0",
                User?.Identity?.Name ?? "System",
                "View Activity List",
                "Activity Module"
            );

            var data = await _context.ZActivity.ToListAsync();
            return View(data);
        }

        public async Task<IActionResult> GetForm(int? id)
        {
            Activityes model;

            if (id == null)
            {
                model = new Activityes();
            }
            else
            {
                model = await _context.ZActivity.FindAsync(id);
                if (model == null)
                {
                    model = new Activityes();
                }
            }

            await _logService.LogViewAsyncFull(
                "ZActivity",
                id?.ToString() ?? "0",
                User?.Identity?.Name ?? "System",
                id == null
                    ? "Open New Activity Form"
                    : $"Open Edit Form for Activity: {model?.EDes ?? "Unknown"}",
                "Activity Module"
            );

            return PartialView("_Form", model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveAsync(Activityes model)
        {
            if (model == null)
            {
                return Json(new { success = false, message = "Invalid data" });
            }

            if (model.ID == 0)
            {
                model.CreateDate = DateTime.Now;
                model.LastUpdate = DateTime.Now;
                _context.ZActivity.Add(model);
                await _context.SaveChangesAsync();

                var idParam = new SqlParameter("@tablename", "ZActivity");
                await _context.Database.ExecuteSqlRawAsync("EXEC SysDefaultFieldsOn @tablename", idParam);

                await _logService.LogChangesAsync(
                    null,
                    model,
                    "ZActivity",
                    model.ID.ToString(),
                    User?.Identity?.Name ?? "System",
                    "Insert"
                );
            }
            else
            {
                var old = await _context.ZActivity.AsNoTracking().FirstOrDefaultAsync(a => a.ID == model.ID);
                if (old == null)
                {
                    return Json(new { success = false, message = "Record not found" });
                }

                model.LastUpdate = DateTime.Now;
                model.CreateDate = old.CreateDate;

                _context.ZActivity.Update(model);
                await _context.SaveChangesAsync();

                var idParam = new SqlParameter("@tablename", "ZActivity");
                await _context.Database.ExecuteSqlRawAsync("EXEC SysDefaultFieldsOn @tablename", idParam);

                await _logService.LogChangesAsync(
                    old,
                    model,
                    "ZActivity",
                    model.ID.ToString(),
                    User?.Identity?.Name ?? "System",
                    "Update"
                );
            }

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.ZActivity.FindAsync(id);
            if (item != null)
            {
                _context.ZActivity.Remove(item);
                await _context.SaveChangesAsync();

                await _logService.LogChangesAsync(
                    item,
                    null,
                    "ZActivity",
                    id.ToString(),
                    User?.Identity?.Name ?? "System",
                    "Delete"
                );
            }
            else
            {
                return Json(new { success = false, message = "Record not found" });
            }

            return Json(new { success = true });
        }
    }
}
