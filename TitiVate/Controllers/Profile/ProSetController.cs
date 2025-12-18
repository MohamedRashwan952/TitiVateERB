using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using TitiVat.Data;
using TitiVat.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace TitiVat.Controllers
{
    [Authorize]
    public class ProSetController : Controller
    {
        private readonly TitiVateContext _context;
        private readonly ILogChangeService _logService;
        public ProSetController(TitiVateContext context, ILogChangeService logService)
        {
            _context = context;
            _logService = logService;
        }

        // ============ BRANCH ============
        public IActionResult BranchAsync()
        {
            //Log screen opening in WLog Change
             _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var data = _context.ZBranch.ToList();
            return View(data);
        }

        public IActionResult GetFormBranch(int? id)
        {
            //Log screen opening in WLog Change
             _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var model = id == null ? new ZBranch() : _context.ZBranch.Find(id);
            return PartialView("_BranchF", model);
        }

        [HttpPost]
        public IActionResult SaveBranch(ZBranch model)
        {
            if (model.ID == 0)
            {
                model.CreateDate = DateTime.Now;
                model.LastUpdate = DateTime.Now;
                _context.ZBranch.Add(model);
            }
            else
            {
                model.LastUpdate = DateTime.Now;
                _context.ZBranch.Update(model);
            }
            _context.SaveChanges();
            _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn @tablename",
                new SqlParameter("@tablename", "ZBranch"));

            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult DeleteBranch(int id)
        {
            //Log screen opening in WLog Change
             _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var item = _context.ZBranch.Find(id);
            if (item != null)
            {
                _context.ZBranch.Remove(item);
                _context.SaveChanges();
            }
            return Json(new { success = true });
        }

        // ============ DEPARTMENT ============
        public IActionResult DepartmentAsync()
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var data = _context.ZDepartment.ToList();
            return View(data);
        }

        public IActionResult GetFormDepartment(int? id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var model = id == null ? new ZDepartment() : _context.ZDepartment.Find(id);
            return PartialView("_DepartmentF", model);
        }

        [HttpPost]
        public IActionResult SaveDepartment(ZDepartment model)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (model.ID == 0)
            {
                model.CreateDate = DateTime.Now;
                model.LastUpdate = DateTime.Now;
                _context.ZDepartment.Add(model);
            }
            else
            {
                model.LastUpdate = DateTime.Now;

                _context.ZDepartment.Update(model);
            }
            _context.SaveChanges();
            _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn @tablename",
                new SqlParameter("@tablename", "ZDepartment"));

            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult DeleteDepartment(int id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var item = _context.ZDepartment.Find(id);
            if (item != null)
            {
                _context.ZDepartment.Remove(item);
                _context.SaveChanges();
            }
            return Json(new { success = true });
        }

        // ============ DIVISION ============
        public IActionResult DivisionAsync()
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var data = _context.ZDivision.ToList();
            return View(data);
        }

        public IActionResult GetFormDivision(int? id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var model = id == null ? new ZDivision() : _context.ZDivision.Find(id);
            return PartialView("_DivisionF", model);
        }

        [HttpPost]
        public IActionResult SaveDivision(ZDivision model)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (model.ID == 0)
            {
                model.CreateDate = DateTime.Now;
                model.LastUpdate = DateTime.Now;
                _context.ZDivision.Add(model);
            }
            else
            {
                model.LastUpdate = DateTime.Now;
                _context.ZDivision.Update(model);
            }
            _context.SaveChanges();
            _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn @tablename",
                new SqlParameter("@tablename", "ZDivision"));

            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult DeleteDivision(int id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var item = _context.ZDivision.Find(id);
            if (item != null)
            {
                _context.ZDivision.Remove(item);
                _context.SaveChanges();
            }
            return Json(new { success = true });
        }

        // ============ COMPANY ============
        public IActionResult CompanyAsync()
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var data = _context.ZEmpCompany.ToList();
            return View(data);
        }

        public IActionResult GetFormCompany(int? id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var model = id == null ? new ZEmpCompany() : _context.ZEmpCompany.Find(id);
            return PartialView("_CompanyF", model);
        }

        [HttpPost]
        public IActionResult SaveCompany(ZEmpCompany model)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (model.ID == 0)
            {
                model.CreateDate = DateTime.Now;
                model.LastUpdate = DateTime.Now;
                _context.ZEmpCompany.Add(model);
            }
            else
            {
                model.LastUpdate = DateTime.Now;
                _context.ZEmpCompany.Update(model);
            }
            _context.SaveChanges();
            _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn @tablename",
                new SqlParameter("@tablename", "ZEmpCompany"));

            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult DeleteCompany(int id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var item = _context.ZEmpCompany.Find(id);
            if (item != null)
            {
                _context.ZEmpCompany.Remove(item);
                _context.SaveChanges();
            }
            return Json(new { success = true });
        }

        // ============ STATUS ============
        public IActionResult StatusAsync()
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var data = _context.ZEmpStatus.ToList();
            return View(data);
        }

        public IActionResult GetFormStatus(int? id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var model = id == null ? new ZEmpStatus() : _context.ZEmpStatus.Find(id);
            return PartialView("_StatusF", model);
        }

        [HttpPost]
        public IActionResult SaveStatus(ZEmpStatus model)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (model.ID == 0)
            {
                model.CreateDate = DateTime.Now;
                model.LastUpdate = DateTime.Now;
                _context.ZEmpStatus.Add(model);
            }
            else
            {
                model.LastUpdate = DateTime.Now;
                _context.ZEmpStatus.Update(model);
            }
            _context.SaveChanges();
            _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn @tablename",
                new SqlParameter("@tablename", "ZEmpStatus"));

            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult DeleteStatus(int id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var item = _context.ZEmpStatus.Find(id);
            if (item != null)
            {
                _context.ZEmpStatus.Remove(item);
                _context.SaveChanges();
            }
            return Json(new { success = true });
        }

        // ============ GENDER ============
        public IActionResult GenderAsync()
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var data = _context.ZGender.ToList();
            return View(data);
        }

        public IActionResult GetFormGender(int? id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var model = id == null ? new ZGender() : _context.ZGender.Find(id);
            return PartialView("_GenderF", model);
        }

        [HttpPost]
        public IActionResult SaveGender(ZGender model)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (model.ID == 0)
            {
                model.CreateDate = DateTime.Now;
                model.LastUpdate = DateTime.Now;
                _context.ZGender.Add(model);
            }
            else
            {
                model.LastUpdate = DateTime.Now;
                _context.ZGender.Update(model);
            }
            _context.SaveChanges();
            _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn @tablename",
                new SqlParameter("@tablename", "ZGender"));

            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult DeleteGender(int id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var item = _context.ZGender.Find(id);
            if (item != null)
            {
                _context.ZGender.Remove(item);
                _context.SaveChanges();
            }
            return Json(new { success = true });
        }

        // ============ JOB CATEGORY ============
        public IActionResult JobCategoryAsync()
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var data = _context.ZJobCategory.ToList();
            return View(data);
        }

        public IActionResult GetFormJobCategory(int? id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var model = id == null ? new ZJobCategory() : _context.ZJobCategory.Find(id);
            return PartialView("_JobCategoryF", model);
        }

        [HttpPost]
        public IActionResult SaveJobCategory(ZJobCategory model)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (model.ID == 0)
            {
                model.CreateDate = DateTime.Now;
                model.LastUpdate = DateTime.Now;
                _context.ZJobCategory.Add(model);
            }
            else
            {
                model.LastUpdate = DateTime.Now;
                _context.ZJobCategory.Update(model);
            }
            _context.SaveChanges();
            _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn @tablename",
                new SqlParameter("@tablename", "ZJobCategory"));

            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult DeleteJobCategory(int id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var item = _context.ZJobCategory.Find(id);
            if (item != null)
            {
                _context.ZJobCategory.Remove(item);
                _context.SaveChanges();
            }
            return Json(new { success = true });
        }

        // ============ JOB TITLE ============
        public IActionResult JobTitleAsync()
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var data = _context.ZJobTitle.ToList();
            return View(data);
        }

        public IActionResult GetFormJobTitle(int? id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var model = id == null ? new ZJobTitle() : _context.ZJobTitle.Find(id);
            return PartialView("_JobTitleF", model);
        }

        [HttpPost]
        public IActionResult SaveJobTitle(ZJobTitle model)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (model.ID == 0)
            {
                model.CreateDate = DateTime.Now;
                model.LastUpdate = DateTime.Now;
                _context.ZJobTitle.Add(model);
            }
            else
            {
                model.LastUpdate = DateTime.Now;
                _context.ZJobTitle.Update(model);
            }
            _context.SaveChanges();
            _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn @tablename",
                new SqlParameter("@tablename", "ZJobTitle"));

            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult DeleteJobTitle(int id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var item = _context.ZJobTitle.Find(id);
            if (item != null)
            {
                _context.ZJobTitle.Remove(item);
                _context.SaveChanges();
            }
            return Json(new { success = true });
        }

        // ============ JOB TYPE ============
        public IActionResult JobTypeAsync()
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var data = _context.ZJobType.ToList();
            return View(data);
        }

        public IActionResult GetFormJobType(int? id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var model = id == null ? new ZJobType() : _context.ZJobType.Find(id);
            return PartialView("_JobTypeF", model);
        }

        [HttpPost]
        public IActionResult SaveJobType(ZJobType model)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (model.ID == 0)
            {
                model.CreateDate = DateTime.Now;
                model.LastUpdate = DateTime.Now;
                _context.ZJobType.Add(model);
            }
            else
            {
                model.LastUpdate = DateTime.Now;
                _context.ZJobType.Update(model);
            }
            _context.SaveChanges();
            _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn @tablename",
                new SqlParameter("@tablename", "ZJobType"));

            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult DeleteJobType(int id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var item = _context.ZJobType.Find(id);
            if (item != null)
            {
                _context.ZJobType.Remove(item);
                _context.SaveChanges();
            }
            return Json(new { success = true });
        }

        // ============ MARITAL STATUS ============
        public IActionResult MaritalStatusAsync()
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var data = _context.ZMaritalStatus.ToList();
            return View(data);
        }

        public IActionResult GetFormMaritalStatus(int? id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var model = id == null ? new ZMaritalStatus() : _context.ZMaritalStatus.Find(id);
            return PartialView("_MaritalStatusF", model);
        }

        [HttpPost]
        public IActionResult SaveMaritalStatus(ZMaritalStatus model)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (model.ID == 0)
            {
                model.CreateDate = DateTime.Now;
                model.LastUpdate = DateTime.Now;
                _context.ZMaritalStatus.Add(model);
            }
            else
            {
                model.LastUpdate = DateTime.Now;
                _context.ZMaritalStatus.Update(model);
            }
            _context.SaveChanges();
            _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn @tablename",
                new SqlParameter("@tablename", "ZMaritalStatus"));

            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult DeleteMaritalStatus(int id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var item = _context.ZMaritalStatus.Find(id);
            if (item != null)
            {
                _context.ZMaritalStatus.Remove(item);
                _context.SaveChanges();
            }
            return Json(new { success = true });
        }

        // ============ NATIONALITY ============
        public IActionResult NationalityAsync()
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var data = _context.ZNationality.ToList();
            return View(data);
        }

        public IActionResult GetFormNationality(int? id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var model = id == null ? new ZNationality() : _context.ZNationality.Find(id);
            return PartialView("_NationalityF", model);
        }

        [HttpPost]
        public IActionResult SaveNationality(ZNationality model)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (model.ID == 0)
            {
                model.CreateDate = DateTime.Now;
                model.LastUpdate = DateTime.Now;
                _context.ZNationality.Add(model);
            }
            else
            {
                model.LastUpdate = DateTime.Now;
                _context.ZNationality.Update(model);
            }
            _context.SaveChanges();
            _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn @tablename",
                new SqlParameter("@tablename", "ZNationality"));

            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult DeleteNationality(int id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var item = _context.ZNationality.Find(id);
            if (item != null)
            {
                _context.ZNationality.Remove(item);
                _context.SaveChanges();
            }
            return Json(new { success = true });
        }

        // ============ POSITION ============
        public IActionResult PositionAsync()
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var data = _context.ZPosition.ToList();
            return View(data);
        }

        public IActionResult GetFormPosition(int? id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var model = id == null ? new ZPosition() : _context.ZPosition.Find(id);
            return PartialView("_PositionF", model);
        }

        [HttpPost]
        public IActionResult SavePosition(ZPosition model)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (model.ID == 0)
            {
                model.CreateDate = DateTime.Now;
                model.LastUpdate = DateTime.Now;
                _context.ZPosition.Add(model);
            }
            else
            {
                model.LastUpdate = DateTime.Now;
                _context.ZPosition.Update(model);
            }
            _context.SaveChanges();
            _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn @tablename",
                new SqlParameter("@tablename", "ZPosition"));

            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult DeletePosition(int id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var item = _context.ZPosition.Find(id);
            if (item != null)
            {
                _context.ZPosition.Remove(item);
                _context.SaveChanges();
            }
            return Json(new { success = true });
        }

        // ============ RELIGION ============
        public IActionResult ReligionAsync()
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var data = _context.ZReligion.ToList();
            return View(data);
        }

        public IActionResult GetFormReligion(int? id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var model = id == null ? new ZReligion() : _context.ZReligion.Find(id);
            return PartialView("_ReligionF", model);
        }

        [HttpPost]
        public IActionResult SaveReligion(ZReligion model)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (model.ID == 0)
            {
                model.CreateDate = DateTime.Now;
                model.LastUpdate = DateTime.Now;
                _context.ZReligion.Add(model);
            }
            else
            {
                model.LastUpdate = DateTime.Now;
                _context.ZReligion.Update(model);
            }
            _context.SaveChanges();
            _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn @tablename",
                new SqlParameter("@tablename", "ZReligion"));

            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult DeleteReligion(int id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var item = _context.ZReligion.Find(id);
            if (item != null)
            {
                _context.ZReligion.Remove(item);
                _context.SaveChanges();
            }
            return Json(new { success = true });
        }

        // ============ SECTION ============
        public IActionResult SectionAsync()
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var data = _context.ZSection.ToList();
            return View(data);
        }

        public IActionResult GetFormSection(int? id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var model = id == null ? new ZSection() : _context.ZSection.Find(id);
            return PartialView("_SectionF", model);
        }

        [HttpPost]
        public IActionResult SaveSection(ZSection model)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (model.ID == 0)
            {
                model.CreateDate = DateTime.Now;
                model.LastUpdate = DateTime.Now;
                _context.ZSection.Add(model);
            }
            else
            {
                model.LastUpdate = DateTime.Now;
                _context.ZSection.Update(model);
            }
            _context.SaveChanges();
            _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn @tablename",
                new SqlParameter("@tablename", "ZSection"));

            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult DeleteSection(int id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var item = _context.ZSection.Find(id);
            if (item != null)
            {
                _context.ZSection.Remove(item);
                _context.SaveChanges();
            }
            return Json(new { success = true });
        }

        // ============ SOCIAL STATUS ============
        public IActionResult SocialStatusAsync()
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var data = _context.ZSocialStatus.ToList();
            return View(data);
        }

        public IActionResult GetFormSocialStatus(int? id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var model = id == null ? new ZSocialStatus() : _context.ZSocialStatus.Find(id);
            return PartialView("_SocialStatusF", model);
        }

        [HttpPost]
        public IActionResult SaveSocialStatus(ZSocialStatus model)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (model.ID == 0)
            {
                model.CreateDate = DateTime.Now;
                model.LastUpdate = DateTime.Now;
                _context.ZSocialStatus.Add(model);
            }
            else
            {
                model.LastUpdate = DateTime.Now;
                _context.ZSocialStatus.Update(model);
            }
            _context.SaveChanges();
            _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn @tablename",
                new SqlParameter("@tablename", "ZSocialStatus"));

            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult DeleteSocialStatus(int id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var item = _context.ZSocialStatus.Find(id);
            if (item != null)
            {
                _context.ZSocialStatus.Remove(item);
                _context.SaveChanges();
            }
            return Json(new { success = true });
        }

        // ============ WORK PLACE ============
        public IActionResult WorkPlaceAsync()
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var data = _context.ZWorkPlace.ToList();
            return View(data);
        }

        public IActionResult GetFormWorkPlace(int? id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var model = id == null ? new ZWorkPlace() : _context.ZWorkPlace.Find(id);
            return PartialView("_WorkPlaceF", model);
        }

        [HttpPost]
        public IActionResult SaveWorkPlace(ZWorkPlace model)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            if (model.ID == 0)
            {
                model.CreateDate = DateTime.Now;
                model.LastUpdate = DateTime.Now;
                _context.ZWorkPlace.Add(model);
            }
            else
            {
                model.LastUpdate = DateTime.Now;
                _context.ZWorkPlace.Update(model);
            }
            _context.SaveChanges();
            _context.Database.ExecuteSqlRaw("EXEC SysDefaultFieldsOn @tablename",
                new SqlParameter("@tablename", "ZWorkPlace"));

            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult DeleteWorkPlace(int id)
        {
            //Log screen opening in WLog Change
            _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var item = _context.ZWorkPlace.Find(id);
            if (item != null)
            {
                _context.ZWorkPlace.Remove(item);
                _context.SaveChanges();
            }
            return Json(new { success = true });
        }
    }
}