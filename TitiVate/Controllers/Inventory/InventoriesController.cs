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

namespace TitiVat.Controllers
{
    [Authorize]
    public class InventoriesController : Controller
    {
        private readonly TitiVateContext _context;
        private readonly ILogChangeService _logService;
        public InventoriesController(TitiVateContext context, ILogChangeService logService)
        {
            _context = context;
            _logService = logService;
        }

        //عرض بيانات مجموعه بالشركه مع اضافة زر باستخدام GetProjectStatistics بيجمع البيانات لكل مشروع بنا عللى التفاصيل
        public async Task<IActionResult> Index()
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            ViewBag.StatusList = await _context.ZStatusInventory.ToListAsync();
            ViewBag.FloorList = await _context.ZFloor.ToListAsync();
            ViewBag.ActivityList = await _context.ZActivity.ToListAsync();
            ViewBag.PhaseList = await _context.ZPhases.ToListAsync();
            var model = await _context.Inventory
                .Include(i => i.ActivityDB)
                .Include(i => i.FloorDB)
                .Include(i => i.PhasesDB)
                .Include(i => i.StatusInventoryDB)
                .Include(i => i.ProjectDB)
                    .ThenInclude(p => p.DevComDB)
                .Include(i => i.ProjectDB)
                    .ThenInclude(p => p.LocationDB)
                .ToListAsync();
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> GetProjectStatistics(int id)
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            // تشغيل الإجراء لتحديث الإحصائيات
            var param = new SqlParameter("@Project", id);
            await _context.Database.ExecuteSqlRawAsync("EXEC InventoryPageIndexCount @Project", param);
            // دالة مساعدة لاسترجاع البيانات من جدول معين
            async Task<List<object>> GetDataAsync<TEntity>(IQueryable<TEntity> query, string title) where TEntity : class
            {
                var list = await query
                    .Where(e => EF.Property<int?>(e, "CountINV") > 0)
                    .Select(e => new {
                        name = EF.Property<string>(e, "EDes"),
                        count = EF.Property<int?>(e, "CountINV")
                    }).ToListAsync<object>();

                list.Insert(0, new { name = $"--- {title} ---", count = "" });
                return list;
            }
            // استرجاع البيانات
            var result = new List<object>();
            result.AddRange(await GetDataAsync(_context.ZStatusInventory, "Status"));
            result.AddRange(await GetDataAsync(_context.ZFloor, "Floor"));
            result.AddRange(await GetDataAsync(_context.ZActivity, "Activity"));
            result.AddRange(await GetDataAsync(_context.ZPhases, "Phase"));
            return Json(result);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            //Log screen opening in WLog Change
             _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var item = _context.Inventory.Find(id);
            if (item != null)
            {
                _context.Inventory.Remove(item);
                _context.SaveChanges();
               
            }
            return Json(new { success = true });
        }
        // GET: Inventories/Create
        public IActionResult Create()
        {
            //Log screen opening in WLog Change
             _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            ViewData["Activity"] = new SelectList(_context.ZActivity, "ID", "ID");
            ViewData["Floor"] = new SelectList(_context.ZFloor, "ID", "ID");
            ViewData["Phases"] = new SelectList(_context.ZPhases, "ID", "ID");
            ViewData["StatusInventory"] = new SelectList(_context.ZStatusInventory, "ID", "ID");
            return View();
        }

        // POST: Inventories/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Inventorys inventory)
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (ModelState.IsValid)
            {
                _context.Add(inventory);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Activity"] = new SelectList(_context.ZActivity, "ID", "ID", inventory.Activity);
            ViewData["Floor"] = new SelectList(_context.ZFloor, "ID", "ID", inventory.Floor);
            ViewData["Phases"] = new SelectList(_context.ZPhases, "ID", "ID", inventory.Phases);
            ViewData["StatusInventory"] = new SelectList(_context.ZStatusInventory, "ID", "ID", inventory.StatusInventory);
            return View(inventory);
        }

        // GET: Inventories/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (id == null)
            {
                return NotFound();
            }
            var inventory = await _context.Inventory.FindAsync(id);
            if (inventory == null)
            {
                return NotFound();
            }
            ViewData["Activity"] = new SelectList(_context.ZActivity.Where(x => x.Show == true), "ID", "EDes", inventory.Activity);
            ViewData["Floor"] = new SelectList(_context.ZFloor.Where(x => x.Show == true), "ID", "EDes", inventory.Floor);
            ViewData["Phases"] = new SelectList(_context.ZPhases.Where(x => x.Show == true), "ID", "EDes", inventory.Phases);
            ViewData["StatusInventory"] = new SelectList(_context.ZStatusInventory.Where(x => x.Show == true), "ID", "EDes", inventory.StatusInventory);
            ViewData["Project"] = new SelectList(_context.ZProjects.Where(x => x.Show == true), "ID", "EDes", inventory.Project);
            ViewData["Selles"] = new SelectList(_context.Sales.Where(x => x.Show == true), "ID", "EDes", inventory.SellesSale);
            ViewData["CompanySales"] = new SelectList(_context.ZCompany.Where(x => x.Active == true), "ID", "EDes", inventory.CompanySales);
            return View(inventory);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Inventorys inventory)
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (id != inventory.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(inventory);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InventoryExists(inventory.ID))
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
            ViewData["Activity"] = new SelectList(_context.ZActivity, "ID", "EDes", inventory.Activity);
            ViewData["Floor"] = new SelectList(_context.ZFloor, "ID", "EDes", inventory.Floor);
            ViewData["Phases"] = new SelectList(_context.ZPhases, "ID", "EDes", inventory.Phases);
            ViewData["StatusInventory"] = new SelectList(_context.ZStatusInventory, "ID", "EDes", inventory.StatusInventory);
            return View(inventory);
        }

        // GET: Inventories/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var inventory = await _context.Inventory
                .Include(i => i.ActivityDB)
                .Include(i => i.FloorDB)
                .Include(i => i.PhasesDB)
                .Include(i => i.StatusInventoryDB)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (inventory == null)
            {
                return NotFound();
            }

            return View(inventory);
        }

        // POST: Inventories/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var item =  _context.Inventory.Find(id);
            if (item != null)
            {
                 _context.Inventory.Remove(item);
                _context.SaveChanges();
                
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Commission()
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var data = await _context.Commissions
                .Include(c => c.InventoryDB).ThenInclude(i => i.ProjectDB)
                .Include(c => c.InventoryDB).ThenInclude(i => i.PhasesDB)
                .Include(c => c.InventoryDB).ThenInclude(i => i.salesDB).ThenInclude(s => s.JobSalesDB)
                .Include(c => c.InventoryDB).ThenInclude(i => i.salesDB).ThenInclude(s => s.ReportingManagerDB)
                .Include(c => c.InventoryDB).ThenInclude(i => i.companysalesDB)
                .ToListAsync();
            var grouped = data
                .Where(x => x.InventoryDB?.ProjectDB != null)
                .GroupBy(x => x.InventoryDB.ProjectDB.EDes ?? "No Project")
                .Select(g => new ProjectViewModel
                {
                    ProjectName = g.Key,
                    Rates = new ProjectRates
                    {
                        SalesDirect = $"{g.First().InventoryDB.ProjectDB.SalesDirectRate} / {g.First().InventoryDB.ProjectDB.SalesDirectPer}",
                        SalesManagerDirect = $"{g.First().InventoryDB.ProjectDB.SalesManagerDirectRate} / {g.First().InventoryDB.ProjectDB.SalesManagerDirectPer}",
                        HeadOfSalesDirect = $"{g.First().InventoryDB.ProjectDB.HeadOfSalesDirectRate} / {g.First().InventoryDB.ProjectDB.HeadOfSalesDirectPer}",
                        OperationDirect = $"{g.First().InventoryDB.ProjectDB.OperationDirectRate} / {g.First().InventoryDB.ProjectDB.OperationDirectPer}",
                        SalesInDirect = $"{g.First().InventoryDB.ProjectDB.SalesInDirectRate} / {g.First().InventoryDB.ProjectDB.SalesInDirectPer}",
                        SalesManagerInDirect = $"{g.First().InventoryDB.ProjectDB.SalesManagerInDirectRate} / {g.First().InventoryDB.ProjectDB.SalesManagerInDirectPer}",
                        HeadOfSalesInDirect = $"{g.First().InventoryDB.ProjectDB.HeadOfSalesInDirectRate} / {g.First().InventoryDB.ProjectDB.HeadOfSalesInDirectPer}",
                        OperationInDirect = $"{g.First().InventoryDB.ProjectDB.OperationInDirectRate} / {g.First().InventoryDB.ProjectDB.OperationInDirectPer}",
                        BrokerCompanyInDirect = $"{g.First().InventoryDB.ProjectDB.BrokerCompanyInDirectRate} / {g.First().InventoryDB.ProjectDB.BrokerCompanyInDirectPer}",
                        SalesIncentiveInDirect = $"{g.First().InventoryDB.ProjectDB.SalesIncentiveInDirectRate} / {g.First().InventoryDB.ProjectDB.SalesIncentiveInDirectPer}",
                        TeamLeaderInDirect = $"{g.First().InventoryDB.ProjectDB.TeamLeaderInDirectRate} / {g.First().InventoryDB.ProjectDB.TeamLeaderInDirectPer}"
                    },
                    UnitHeaders = g.Select(u => new UnitHeaderViewModel
                    {
                        UnitCode = u.InventoryDB.UnitCode,
                        Floor = u.InventoryDB.Floor?.ToString(),
                        Phases = u.InventoryDB.PhasesDB?.EDes,
                        OriginalPrice = u.InventoryDB.OriginalPrice ?? 0,
                        PriceAfterDiscount = u.InventoryDB.PriceAfterDiscount ?? 0,
                        PriceSale = u.InventoryDB.PriceSale ?? 0,
                        DateSale = u.InventoryDB.DateSale,
                        SalesName = u.InventoryDB.salesDB?.EDes,
                        SalesJob = u.InventoryDB.salesDB?.JobSalesDB?.EDes,
                        ManagerName = u.InventoryDB.salesDB?.ReportingManagerDB?.EDes,
                        CompanyName = u.InventoryDB.companysalesDB?.EDes,
                        ManagerCompanyName = u.InventoryDB.companysalesDB?.EmpName,
                        ManagerCompanyPhone = u.InventoryDB.companysalesDB?.Phone
                    }).ToList(),
                    UnitCommissions = g.Select(u => new UnitCommissionViewModel
                    {
                        UnitCode = u.InventoryDB.UnitCode,
                        PriceSale = u.InventoryDB.PriceSale ?? 0,
                        DateSale = u.InventoryDB.DateSale,
                        SalesName = u.InventoryDB.salesDB?.EDes,
                        SalesJob = u.InventoryDB.salesDB?.JobSalesDB?.EDes,
                        ManagerName = u.InventoryDB.salesDB?.ReportingManagerDB?.EDes,
                        CompanyName = u.InventoryDB.companysalesDB?.EDes,
                        SalesDirectRate = u.SalesDirectRate ?? 0,
                        SalesDirectComm = u.SalesDirectComm ?? 0,
                        SalesManagerDirectRate = u.SalesManagerDirectRate ?? 0,
                        SalesManagerDirectComm = u.SalesManagerDirectComm ?? 0,
                        HeadOfSalesDirectRate = u.HeadOfSalesDirectRate ?? 0,
                        HeadOfSalesDirectComm = u.HeadOfSalesDirectComm ?? 0,
                        OperationDirectRate = u.OperationDirectRate ?? 0,
                        OperationDirectComm = u.OperationDirectComm ?? 0,
                        SalesInDirectRate = u.SalesInDirectRate ?? 0,
                        SalesInDirectComm = u.SalesInDirectComm ?? 0,
                        SalesManagerInDirectRate = u.SalesManagerInDirectRate ?? 0,
                        SalesManagerInDirectComm = u.SalesManagerInDirectComm ?? 0,
                        HeadOfSalesInDirectRate = u.HeadOfSalesInDirectRate ?? 0,
                        HeadOfSalesInDirectComm = u.HeadOfSalesInDirectComm ?? 0,
                        OperationInDirectRate = u.OperationInDirectRate ?? 0,
                        OperationInDirectComm = u.OperationInDirectComm ?? 0,
                        BrokerCompanyInDirectRate = u.BrokerCompanyInDirectRate ?? 0,
                        BrokerCompanyInDirectComm = u.BrokerCompanyInDirectComm ?? 0,
                        SalesIncentiveInDirectRate = u.SalesIncentiveInDirectRate ?? 0,
                        SalesIncentiveInDirectComm = u.SalesIncentiveInDirectComm ?? 0,
                        TeamLeaderInDirectRate = u.TeamLeaderInDirectRate ?? 0,
                        TeamLeaderInDirectComm = u.TeamLeaderInDirectComm ?? 0
                    }).ToList()
                })
                .ToList();
            return View(grouped);
        }


        [HttpPost]
        public IActionResult Calculate()
        {
            //Log screen opening in WLog Change
             _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            try
            {
                // تشغيل الإجراء المخزن وجلب نتيجة الاستعلام (الذي قد يحتوي على رسالة الخطأ)
                var errorResults = _context.ErrorProjects
                    .FromSqlRaw("EXEC WPPA_CalcCommPerMonth")
                    .ToList();

                if (errorResults.Any() && !string.IsNullOrEmpty(errorResults[0].Issue))
                {
                    TempData["ErrorMessage"] = string.Join("<br>", errorResults.Select(e => $"Project: {e.ProjectName ?? "Unknown"} - Issue: {e.Issue}"));
                }
                else
                {
                    TempData["SuccessMessage"] = "Commission calculation completed successfully.";
                }
            }
            catch (SqlException ex)
            {
                if (ex.Message.Contains("Divide by zero"))
                {
                    TempData["ErrorMessage"] = "Error: Division by zero occurred during commission calculation.";
                }
                else
                {
                    TempData["ErrorMessage"] = "An unexpected database error occurred: " + ex.Message;
                }
            }

            return RedirectToAction("Commission");
        }



        private bool InventoryExists(int id)
        {
            return _context.Inventory.Any(e => e.ID == id);
        }
    }
}
