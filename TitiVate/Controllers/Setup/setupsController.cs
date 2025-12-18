using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TitiVat.Data;
using TitiVat.Models;

namespace TitiVat.Controllers
{
    [Authorize]
    public class setupsController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly TitiVateContext _context;
        private readonly ILogChangeService _logService;
        public setupsController(ILogger<HomeController> logger, TitiVateContext context, ILogChangeService logService)
        {
            _logger = logger;
            _context = context;
            _logService = logService;
        }


        // صفحة الإعدادات: تحميل المجموعات مع الإعدادات التابعة لكل مجموعة
        public async Task<IActionResult> Settings()
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            // تحميل المجموعات بترتيب مع عناصر WXSets المرتبطة والمفعلة
            var groups = await _context.WXSetGr
                .OrderBy(g => g.SortOrder)
                .ToListAsync();
            // لكل مجموعة، نحمل إعداداتها المرتبطة والمفعلة ومترتبة
            foreach (var group in groups)
            {
                group.WXSets = await _context.WXSet
                    .Where(s => s.GroupID == group.ID && s.ShowInMenu)
                    .OrderBy(s => s.SortOrder)
                    .ToListAsync();
            }
            return View(groups);
        }

    }
}

