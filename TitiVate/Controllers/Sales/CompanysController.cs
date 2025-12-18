using System;
using System.Collections.Generic;
using System.Drawing.Printing;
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
    public class CompanysController : Controller
    {
        private readonly TitiVateContext _context;
        private readonly ILogChangeService _logService;
        private const int PageSize = 1;
        public CompanysController(TitiVateContext context, ILogChangeService logService)
        {
            _context = context;
            _logService = logService;
        }
        public async Task<IActionResult> Table()
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);
            var companies = await _context.ZCompany.ToListAsync();
            return View(companies);
        }

        public async Task<IActionResult> GetForm(int id)
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);
            var model = id == 0 ? new Company() : await _context.ZCompany.FindAsync(id);
            return PartialView("_Form", model);
        }


        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var company = await _context.ZCompany.FindAsync(id);
            if (company == null)
                return NotFound();
            _context.ZCompany.Remove(company);
            await _context.SaveChangesAsync();
            return Ok();
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var pageSize = 1;
            var total = await _context.ZCompany.CountAsync();
            var companies = await _context.ZCompany.OrderBy(c => c.ID).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            var totalPages = (int)Math.Ceiling((double)total / pageSize);
            var start = Math.Max(1, page - 2);
            var end = Math.Min(totalPages, page + 2);

            var viewModel = new CompanyPagedViewModel
            {
                Company = companies.FirstOrDefault(),
                CurrentPage = page,
                TotalPages = totalPages,
                StartPage = start,
                EndPage = end
            };
            return View(viewModel);
        }

        // GET: Companys/Create
        public IActionResult Create()
        {
            //Log screen opening in WLog Change
             _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            return View();
        }

        // POST: Companys/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Company Company)
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (ModelState.IsValid)
            {
                Company.CreateDate = DateTime.Now;
                Company.LastUpdate = DateTime.Now;
                _context.Add(Company);
                await _context.SaveChangesAsync();
                var idParam = new SqlParameter("@tablename", "ZCompany");
                await _context.Database.ExecuteSqlRawAsync("EXEC SysDefaultFieldsOn @tablename", idParam);
                
                return RedirectToAction(nameof(Index));
            }
            return View(Company);
        }

        // GET: Companys/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (id == null)
            {
                return NotFound();
            }
            var zCompany = await _context.ZCompany.FindAsync(id);
            if (zCompany == null)
            {
                return NotFound();
            }
            return View(zCompany);
        }

        // POST: Companys/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,Company Company)
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (id != Company.ID)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                try
                {
                    var oldData = await _context.ZCompany.AsNoTracking().FirstOrDefaultAsync(x => x.ID == Company.ID);
                    Company.LastUpdate = DateTime.Now;
                    _context.Update(Company);
                    var idParam = new SqlParameter("@tablename", "ZCompany");
                    await _context.Database.ExecuteSqlRawAsync("EXEC SysDefaultFieldsOn @tablename", idParam);
                    await _context.SaveChangesAsync();
                    
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ZCompanyExists(Company.ID))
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
            return View(Company);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateLogo(int id, IFormFile SingleFile)
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var company = await _context.ZCompany.FindAsync(id);

            if (company == null)
                return NotFound();
            // ✅ تحديث الشعار فقط
            if (SingleFile != null && SingleFile.Length > 0)
            {
                using var memoryStream = new MemoryStream();
                await SingleFile.CopyToAsync(memoryStream);
                company.Logo = memoryStream.ToArray();
                company.LastUpdate = DateTime.Now;
                _context.ZCompany.Update(company);
                await _context.SaveChangesAsync();
                // ✅ استدعاء SP لتحديث الـ default fields
                var idParam = new SqlParameter("@tablename", "ZCompany");
                await _context.Database.ExecuteSqlRawAsync("EXEC SysDefaultFieldsOn @tablename", idParam);
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ZCompanyExists(int id)
        {
            return _context.ZCompany.Any(e => e.ID == id);
        }
    }
}
