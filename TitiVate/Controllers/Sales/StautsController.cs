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

namespace TitiVat.Controllers
{
    [Authorize]
    public class StautsController : Controller
    {
        private readonly TitiVateContext _context;
        private readonly ILogChangeService _logService;
        public StautsController(TitiVateContext context, ILogChangeService logService)
        {
            _context = context;
            _logService = logService;
        }

        // GET: Stauts
        public async Task<IActionResult> Index()
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var model = _context.ZStauts.AsQueryable();

            return View(await model.ToListAsync());
        }
        // GET: Stauts/Create
        public IActionResult Create()
        {
            //Log screen opening in WLog Change
             _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Des,EDes,CreateDate,LastUpdate")] Stauts model)
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (ModelState.IsValid)
            {
                model.LastUpdate = DateTime.Now;
                model.CreateDate = DateTime.Now;

                _context.Add(model);
                await _context.SaveChangesAsync();
                var idParam = new SqlParameter("@tablename", "ZStauts");
                await _context.Database.ExecuteSqlRawAsync("EXEC SysDefaultFieldsOn @tablename", idParam);
                
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Stauts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (id == null)
            {
                return NotFound();
            }
            var model = await _context.ZStauts.FindAsync(id);
            if (model == null)
            {
                return NotFound();
            }
            return View(model);
        }

        // POST: Stauts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Des,EDes,CreateDate,LastUpdate")] Stauts model)
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (id != model.ID)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                try
                {
                    var oldData = await _context.ZStauts.AsNoTracking().FirstOrDefaultAsync(x => x.ID == model.ID);
                    model.LastUpdate = DateTime.Now;
                    _context.Update(model);
                    _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn {0}", "ZStauts");
                    await _context.SaveChangesAsync();
                    
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ZStautsExists(model.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var model = await _context.ZStauts.FindAsync(id);
            if (model == null)
            {
                return NotFound();  // أو ترجع رسالة مناسبة لو العنصر مش موجود
            }
            // استعلام نسخة بدون تتبع لتسجيل اللوج
            var deletedData = await _context.ZStauts.AsNoTracking().FirstOrDefaultAsync(x => x.ID == id);
            _context.ZStauts.Remove(model);
            await _context.SaveChangesAsync();
            
            return Json(new { isValid = true, redirectUrl = Url.Action("Index", "Stauts") });
        }

        private bool ZStautsExists(int id)
        {
            return _context.ZStauts.Any(e => e.ID == id);
        }
    }
}
