using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using TitiVat.Data;
using TitiVat.Models;
using TitiVat.Service;

namespace TitiVat.Controllers
{
    [Authorize]
    public class ProfilesController : Controller
    {
        private readonly TitiVateContext _context;
        private readonly ILogChangeService _logService;
        private readonly IConfiguration _config;
        private readonly IEmployeeService _employeeService;
        public ProfilesController(TitiVateContext context, IConfiguration config, IEmployeeService employeeService, ILogChangeService logService)
        {
            _context = context;
            _config = config;
            _employeeService = employeeService;
            _logService = logService;
        }
        private int GenerateNewTCN()
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var StartProCode = _context.wSysSettings.FirstOrDefault();
            int StartProcode = StartProCode?.StartProCode ?? 1; // Default fallback value
            // الحصول على أعلى EmpID موجود حاليًا
            int maxTCN = _context.Profile.Max(u => (int?)u.TCN) ?? 0;
            // اختيار الأكبر بين StartEmpID و maxEmpID ثم نضيف عليه 1
            int newTCN = Math.Max(StartProcode, maxTCN) + 1;
            return newTCN;
        }
        // GET: Profiles
        public async Task<IActionResult> Index(int? tcn, string searchTerm, bool ShowActiveOnly = true, int page = 1)
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);
            const int pageSize = 1;
            // ✅ حماية ضد page سالب أو صفر
            if (page < 1)
                page = 1;
            var query = _context.Profile
                .Include(p => p.StatusDB)
                .AsQueryable();
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                if (long.TryParse(searchTerm, out long tcnNumber))
                {
                    query = query.Where(p =>
                        p.TCN == tcnNumber ||
                        p.EName.Contains(searchTerm) ||
                        p.Name.Contains(searchTerm));
                }
                else
                {
                    query = query.Where(p =>
                        p.EName.Contains(searchTerm) ||
                        p.Name.Contains(searchTerm));
                }
            }
            if (ShowActiveOnly)
                query = query.Where(p => p.StatusDB.ID == 1 );
            else
                query = query.Where(p => p.StatusDB.ID >= 1);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var profiles = await query
                .OrderBy(p => p.ID)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // تحميل الموظف المحدد (لو id تم تمريره)
            Profile selectedProfile = null;
            if (tcn.HasValue)
            {
                selectedProfile = await _context.Profile?.Include(p => p.StatusDB).FirstOrDefaultAsync(p => p.TCN == tcn.Value);
            }
            // تحميل جدول WebView SQL (لو موجود)
            var dynamicTableData = new DynamicTableModel();
            var webView = await _context.WebViwe.FindAsync(1);
            if (webView != null && !string.IsNullOrWhiteSpace(webView.SqlQuery))
            {
                var connectionString = _config.GetConnectionString("TitiVateContext");
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(webView.SqlQuery, connection))
                {
                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        for (int i = 0; i < reader.FieldCount; i++)
                            dynamicTableData.Columns.Add(reader.GetName(i));

                        while (await reader.ReadAsync())
                        {
                            var row = new Dictionary<string, object>();
                            foreach (var col in dynamicTableData.Columns)
                                row[col] = reader[col];
                            dynamicTableData.Rows.Add(row);
                        }
                    }
                }
            }
            var viewModel = new ProfileIndexViewModel
            {
                Profiles = profiles,
                CurrentPage = page,
                TotalPages = totalPages,
                SearchTerm = searchTerm,
                ShowActiveOnly = ShowActiveOnly,
                DynamicTableData = dynamicTableData,
                SelectedProfile = selectedProfile
            };
            return View(viewModel);
        }


        public IActionResult GoToEmployee(int tcn)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (tcn <= 0)
                return BadRequest("TCN is required");
            var employee = _employeeService.GetEmployeeByTcn(tcn);
            if (employee == null)
                return NotFound("Employee not found");
            // نحسب رقم الصفحة التي يقع فيها الموظف
            int pageSize = 1; // ← غيرها حسب حجم الصفحة الفعلي
            int position = _context.Profile
                .Where(p => p.TCN <= employee.TCN && p.Status == 1) // أو حسب ترتيب معين لو عندك
                .OrderBy(p => p.TCN)
                .Count();
            int pageNumber = (int)Math.Ceiling(position / (double)pageSize);
            // نوجه المستخدم للصفحة المناسبة وفيها ID الموظف
            return RedirectToAction("Index", new { page = pageNumber, tcn = employee.TCN });
        }


        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var model = await _context.Profile.FindAsync(id);
            if (model == null)
                return NotFound();
            _context.Profile.Remove(model);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateLogo(int id, IFormFile SingleFile)
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var model = await _context.Profile.FindAsync(id);
            if (model == null)
                return NotFound();
            // ✅ تحديث الشعار فقط
            if (SingleFile != null && SingleFile.Length > 0)
            {
                using var memoryStream = new MemoryStream();
                await SingleFile.CopyToAsync(memoryStream);
                model.Logo = memoryStream.ToArray();
                model.LastUpdate = DateTime.Now;
                _context.Profile.Update(model);
                await _context.SaveChangesAsync();
                // ✅ استدعاء SP لتحديث الـ default fields
                var idParam = new SqlParameter("@tablename", "Profile");
                await _context.Database.ExecuteSqlRawAsync("EXEC SysDefaultFieldsOn @tablename", idParam);
            }
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Create()
        {
            //Log screen opening in WLog Change
             _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var Newtcn = GenerateNewTCN();
            ViewData["Branch"] = new SelectList(_context.ZBranch, "ID", "EDes");
            ViewData["Company"] = new SelectList(_context.ZEmpCompany, "ID", "EDes");
            ViewData["Department"] = new SelectList(_context.ZDepartment, "ID", "EDes");
            ViewData["Division"] = new SelectList(_context.ZDivision, "ID", "EDes");
            ViewData["Gender"] = new SelectList(_context.ZGender, "ID", "EDes");
            ViewData["JobCategory"] = new SelectList(_context.ZJobCategory, "ID", "EDes");
            ViewData["JobTitle"] = new SelectList(_context.ZJobTitle, "ID", "EDes");
            ViewData["JobType"] = new SelectList(_context.ZJobType, "ID", "EDes");
            ViewData["MaritalStatus"] = new SelectList(_context.ZMaritalStatus, "ID", "EDes");
            ViewData["Nationality"] = new SelectList(_context.ZNationality, "ID", "EDes");
            ViewData["Position"] = new SelectList(_context.ZPosition, "ID", "EDes");
            ViewData["Religion"] = new SelectList(_context.ZReligion, "ID", "EDes");
            ViewData["Section"] = new SelectList(_context.ZSection, "ID", "EDes");
            ViewData["SocialStatus"] = new SelectList(_context.ZSocialStatus, "ID", "EDes");
            ViewData["Status"] = new SelectList(_context.ZEmpStatus, "ID", "EDes");
            ViewData["WorkPlace"] = new SelectList(_context.ZWorkPlace, "ID", "EDes");
            // 🔹 تسجيل فتح المودال في اللوج
            var model = new Profile
            {
                TCN = Newtcn
            };

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,TCN,Name,EName,BirthDate,Gender,MaritalStatus,Mobile,Email,Address,HiringDate,JobTitle,Department,Division,Status,Branch,WorkPlace,Section,Position,JobCategory,JobType,Company,SocialStatus,NoKids,Religion,FileNo,Nationality,NationalID,NationalIDIssueDate,NationalIDEndDate,Passport,PassportIssueDate,PassportEndDate,ResidencyType,ResidencyEndDate,ResidencyIssueDate,Active,CreateDate,LastUpdate,Logo")] Profile profile)
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);
            if (ModelState.IsValid)
            {
                profile.CreateDate = DateTime.Now;
                profile.LastUpdate = DateTime.Now;
                _context.Add(profile);
                await _context.SaveChangesAsync();
                var idParam = new SqlParameter("@tablename", "profile");
                await _context.Database.ExecuteSqlRawAsync("EXEC SysDefaultFieldsOn @tablename", idParam);
                

                return RedirectToAction(nameof(Index), new { tcn = profile.TCN });
            }
            ViewData["Branch"] = new SelectList(_context.ZBranch, "ID", "EDes", profile.Branch);
            ViewData["Company"] = new SelectList(_context.ZEmpCompany, "ID", "EDes", profile.Company);
            ViewData["Department"] = new SelectList(_context.ZDepartment, "ID", "EDes", profile.Department);
            ViewData["Division"] = new SelectList(_context.ZDivision, "ID", "EDes", profile.Division);
            ViewData["Gender"] = new SelectList(_context.ZGender, "ID", "ID", profile.Gender);
            ViewData["JobCategory"] = new SelectList(_context.ZJobCategory, "ID", "EDes", profile.JobCategory);
            ViewData["JobTitle"] = new SelectList(_context.ZJobTitle, "ID", "EDes", profile.JobTitle);
            ViewData["JobType"] = new SelectList(_context.ZJobType, "ID", "EDes", profile.JobType);
            ViewData["MaritalStatus"] = new SelectList(_context.ZMaritalStatus, "ID", "EDes", profile.MaritalStatus);
            ViewData["Nationality"] = new SelectList(_context.ZNationality, "ID", "EDes", profile.Nationality);
            ViewData["Position"] = new SelectList(_context.ZPosition, "ID", "EDes", profile.Position);
            ViewData["Religion"] = new SelectList(_context.ZReligion, "ID", "EDes", profile.Religion);
            ViewData["Section"] = new SelectList(_context.ZSection, "ID", "EDes", profile.Section);
            ViewData["SocialStatus"] = new SelectList(_context.ZSocialStatus, "ID", "EDes", profile.SocialStatus);
            ViewData["Status"] = new SelectList(_context.ZEmpStatus, "ID", "EDes", profile.Status);
            ViewData["WorkPlace"] = new SelectList(_context.ZWorkPlace, "ID", "EDes", profile.WorkPlace);
            return View(profile);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (id == null)
            {
                return NotFound();
            }

            var profile = await _context.Profile.FindAsync(id);
            if (profile == null)
            {
                return NotFound();
            }
            ViewData["Branch"] = new SelectList(_context.ZBranch, "ID", "EDes", profile.Branch);
            ViewData["Company"] = new SelectList(_context.ZEmpCompany, "ID", "EDes", profile.Company);
            ViewData["Department"] = new SelectList(_context.ZDepartment, "ID", "EDes", profile.Department);
            ViewData["Division"] = new SelectList(_context.ZDivision, "ID", "EDes", profile.Division);
            ViewData["Gender"] = new SelectList(_context.ZGender, "ID", "ID", profile.Gender);
            ViewData["JobCategory"] = new SelectList(_context.ZJobCategory, "ID", "EDes", profile.JobCategory);
            ViewData["JobTitle"] = new SelectList(_context.ZJobTitle, "ID", "EDes", profile.JobTitle);
            ViewData["JobType"] = new SelectList(_context.ZJobType, "ID", "EDes", profile.JobType);
            ViewData["MaritalStatus"] = new SelectList(_context.ZMaritalStatus, "ID", "EDes", profile.MaritalStatus);
            ViewData["Nationality"] = new SelectList(_context.ZNationality, "ID", "EDes", profile.Nationality);
            ViewData["Position"] = new SelectList(_context.ZPosition, "ID", "EDes", profile.Position);
            ViewData["Religion"] = new SelectList(_context.ZReligion, "ID", "EDes", profile.Religion);
            ViewData["Section"] = new SelectList(_context.ZSection, "ID", "EDes", profile.Section);
            ViewData["SocialStatus"] = new SelectList(_context.ZSocialStatus, "ID", "EDes", profile.SocialStatus);
            ViewData["Status"] = new SelectList(_context.ZEmpStatus, "ID", "EDes", profile.Status);
            ViewData["WorkPlace"] = new SelectList(_context.ZWorkPlace, "ID", "EDes", profile.WorkPlace);
            return View(profile);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Profile profile)
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (id != profile.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var oldData = await _context.ZCompany.AsNoTracking().FirstOrDefaultAsync(x => x.ID == profile.ID);
                    profile.LastUpdate = DateTime.Now;
                    _context.Update(profile);
                    var idParam = new SqlParameter("@tablename", "Profile");
                    await _context.Database.ExecuteSqlRawAsync("EXEC SysDefaultFieldsOn @tablename", idParam);
                    await _context.SaveChangesAsync();
                    
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProfileExists(profile.ID))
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
            ViewData["Branch"] = new SelectList(_context.ZBranch, "ID", "ID", profile.Branch);
            ViewData["Company"] = new SelectList(_context.ZEmpCompany, "ID", "ID", profile.Company);
            ViewData["Department"] = new SelectList(_context.ZDepartment, "ID", "ID", profile.Department);
            ViewData["Division"] = new SelectList(_context.ZDivision, "ID", "ID", profile.Division);
            ViewData["Gender"] = new SelectList(_context.ZGender, "ID", "ID", profile.Gender);
            ViewData["JobCategory"] = new SelectList(_context.ZJobCategory, "ID", "ID", profile.JobCategory);
            ViewData["JobTitle"] = new SelectList(_context.ZJobTitle, "ID", "ID", profile.JobTitle);
            ViewData["JobType"] = new SelectList(_context.ZJobType, "ID", "ID", profile.JobType);
            ViewData["MaritalStatus"] = new SelectList(_context.ZMaritalStatus, "ID", "ID", profile.MaritalStatus);
            ViewData["Nationality"] = new SelectList(_context.ZNationality, "ID", "ID", profile.Nationality);
            ViewData["Position"] = new SelectList(_context.ZPosition, "ID", "ID", profile.Position);
            ViewData["Religion"] = new SelectList(_context.ZReligion, "ID", "ID", profile.Religion);
            ViewData["Section"] = new SelectList(_context.ZSection, "ID", "ID", profile.Section);
            ViewData["SocialStatus"] = new SelectList(_context.ZSocialStatus, "ID", "ID", profile.SocialStatus);
            ViewData["Status"] = new SelectList(_context.ZEmpStatus, "ID", "ID", profile.Status);
            ViewData["WorkPlace"] = new SelectList(_context.ZWorkPlace, "ID", "ID", profile.WorkPlace);
            return View(profile);
        }



        private bool ProfileExists(int id)
        {
            return _context.Profile.Any(e => e.ID == id);
        }

    }
}
