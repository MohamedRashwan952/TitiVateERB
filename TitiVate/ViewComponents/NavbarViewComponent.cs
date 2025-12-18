using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TitiVat.Data; // اسم الـ DbContext
using TitiVat.Models; // هنعمل فيه الـ ViewModel
using System.Linq;
using System.Threading.Tasks;

namespace TitiVat.ViewComponents
{
    public class NavbarViewComponent : ViewComponent
    {
        private readonly TitiVateContext _context; // أو اسم DbContext عندك

        public NavbarViewComponent(TitiVateContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var currentLang = HttpContext.Session.GetString("CurrentLang") ?? "EN";
            var currentUser = HttpContext.Session.GetString("UserName") ?? "Guest";
            var userImage = HttpContext.Session.GetString("UserLogo") ?? "/Img/LogoDif.png";
            var userEmail = HttpContext.Session.GetString("UserEmail") ?? "No Registered Email";
            // جلب القوائم الفعالة مع الصفحات النشطة
            var groups = await _context.WXGroup
                .Where(g => g.IsActive)
                .OrderBy(g => g.SortOrder)
                .Select(g => new NavbarGroup
                {
                    GroupID = g.ID,
                    GroupName = currentLang == "EN" ? g.EDes : g.EDes,
                    Links = _context.WXCon
                        .Where(x => x.GroupID == g.ID && x.ShowInMenu)
                        .OrderBy(x => x.SortOrder)
                        .Select(x => new NavbarLink
                        {
                            Title = currentLang == "EN" ? x.EDes : x.EDes,
                            Area = x.AspAr,
                            Controller = x.AspCont,
                            Action = x.AspAc,
                            IconClass = x.IconClass
                        }).ToList()
                }).ToListAsync();

            var model = new NavbarViewModel
            {
                UserName = currentUser,
                UserImagePath = userImage,
                UserEmail = userEmail,
                Groups = groups,
                CurrentLang = currentLang
            };

            return View("Default", model); // يربط بـ Views/Shared/Components/Navbar/Default.cshtml
        }
    }
}
