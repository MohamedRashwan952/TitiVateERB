using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TitiVat.Data;
using TitiVat.Models;
namespace TitiVat.Controllers
{
    public class DashBoardController : Controller
    {
        private readonly TitiVateContext _context;
     
        public DashBoardController(TitiVateContext context)
        {
            _context = context;
            
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult InventoryPhasesByProject()
        {
            var rawData = _context.Inventory
                .Include(i => i.PhasesDB)
                .Include(i => i.ProjectDB)
                .GroupBy(i => new
                {
                    Project = i.ProjectDB.EDes,
                    Phase = i.PhasesDB.EDes
                })
                .Select(g => new
                {
                    g.Key.Project,
                    g.Key.Phase,
                    Count = g.Count()
                })
                .ToList();

            var groupedData = rawData
                .GroupBy(x => x.Project)
                .Select(g => new InventoryPhasesByProjectVM
                {
                    Project = g.Key,
                    Phases = g.Select(p => new PhaseCount
                    {
                        Phase = p.Phase,
                        Count = p.Count
                    }).ToList()
                }).ToList();

            return View(groupedData);
        }
        public IActionResult GroupedProjectChart()
        {
            var data = _context.Inventory
             .Include(i => i.ProjectDB)
             .Include(i => i.PhasesDB)
             .Include(i => i.StatusInventoryDB)
             .Where(i =>
                 i.ProjectDB != null &&
                 i.PhasesDB != null &&
                 i.StatusInventoryDB != null
             )
             .ToList();

            var result = data
                .GroupBy(i => i.ProjectDB.EDes)
                .Select(projectGroup => new
                {
                    Project = projectGroup.Key,
                    StatusData = projectGroup
                        .GroupBy(i => i.StatusInventoryDB.EDes)
                        .Select(s => new { Label = s.Key, Count = s.Count() })
                        .ToList(),
                    PhaseData = projectGroup
                        .GroupBy(i => i.PhasesDB.EDes)
                        .Select(p => new { Label = p.Key, Count = p.Count() })
                        .ToList()
                })
                .ToList();


            return View(result);
        }
        public IActionResult ProjectInventory()
        {

            return View();
        }
        [HttpGet]
        public JsonResult GetProjectSummary()
        {

            var data = _context.Inventory
                .Include(i => i.ProjectDB)
                .GroupBy(i => i.ProjectDB.EDes)
                .Select(g => new
                {
                    Project = g.Key,
                    Count = g.Count()
                })
                .ToList();

            return Json(data);
        }
        [HttpGet]
        public JsonResult GetProjectStatusPricesSummary()
        {

            var data = _context.Inventory
                .Include(i => i.ProjectDB)
                .Include(i => i.StatusInventoryDB)
                .GroupBy(i => new
                {
                    Project = i.ProjectDB.EDes,
                    Status = i.StatusInventoryDB.EDes
                })
                .Select(g => new
                {
                    Project = g.Key.Project,
                    Status = g.Key.Status,
                    UnitCount = g.Count()
                })
                .ToList();


            return Json(data);
        }
        [HttpGet]
        public JsonResult GetProjectPhasePricesSummary()
        {
            var data = _context.Inventory
                .Include(i => i.ProjectDB)
                .Include(i => i.PhasesDB)
                .GroupBy(i => new
                {
                    Project = i.ProjectDB.EDes,
                    Phase = i.PhasesDB.EDes
                })
                .Select(g => new
                {
                    Project = g.Key.Project,
                    Phase = g.Key.Phase,
                    UnitCount = g.Count()
                })
                .ToList();


            return Json(data);
        }
        [HttpGet]
        public IActionResult GetSalesByMonth()
        {
            var data = _context.Inventory
                .Include(i => i.ProjectDB)
                .Where(i => i.DateSale != null && i.ProjectDB != null)
                .GroupBy(i => new
                {
                    ProjectName = i.ProjectDB.EDes,
                    Month = i.DateSale.Value.Month
                })
                .Select(g => new SalesByMonthViewModel
                {
                    Project = g.Key.ProjectName,
                    Month = g.Key.Month,
                    Units = g.Count(),
                    TotalSale = g.Sum(x => x.PriceSale ?? 0)
                })
                .OrderBy(g => g.Project)
                .ThenBy(g => g.Month)
                .ToList();


            return View("GetSalesByMonth", data);
        }
        [HttpGet]
        public IActionResult GetSalesByYear(int? fromYear, int? toYear)
        {

            var salesQuery = _context.Inventory
                .Include(i => i.ProjectDB)
                .Where(i => i.DateSale != null && i.ProjectDB != null);

            // استخراج أقصى وأدنى سنة من البيانات
            var minYear = salesQuery.Min(i => i.DateSale.Value.Year);
            var maxYear = salesQuery.Max(i => i.DateSale.Value.Year);

            fromYear ??= minYear;
            toYear ??= maxYear;

            var data = salesQuery
                .Where(i => i.DateSale.Value.Year >= fromYear && i.DateSale.Value.Year <= toYear)
                .GroupBy(i => new
                {
                    ProjectName = i.ProjectDB.EDes,
                    Year = i.DateSale.Value.Year
                })
                .Select(g => new SalesByYearViewModel
                {
                    Project = g.Key.ProjectName,
                    Year = g.Key.Year,
                    Units = g.Count(),
                    TotalSale = g.Sum(x => x.PriceSale ?? 0)
                })
                .OrderBy(g => g.Project)
                .ThenBy(g => g.Year)
                .ToList();

            ViewBag.FromYear = fromYear;
            ViewBag.ToYear = toYear;
            ViewBag.MinYear = minYear;
            ViewBag.MaxYear = maxYear;


            return View("GetSalesByYear", data);
        }

    }
}
