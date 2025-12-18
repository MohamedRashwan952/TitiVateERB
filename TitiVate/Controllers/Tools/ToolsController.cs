using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TitiVat.Data;
using TitiVat.Models;
using TitiVat.Models.inventory;

namespace TitiVat.Controllers
{
    [Authorize]
    public class ToolsController : Controller
    {
        private readonly TitiVateContext _context;
        private readonly IConfiguration _config;
        private readonly ILogChangeService _logService;

        public ToolsController(TitiVateContext context, IConfiguration config, ILogChangeService logService)
        {
            _context = context;
            _config = config;
            _logService = logService;
        }

        [HttpGet]
        public async Task<IActionResult> RunPros(int? selectedQueryId)
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var model = new RunQueryViewModel();

            // جلب كل الاستعلامات اللي ViweIN = 1
            model.Queries = await _context.WebViwe
                .Where(w => w.ViweIN == 1)
                .ToListAsync();

            model.SelectedQueryId = selectedQueryId;

            // تسجيل فتح الصفحة
            var userName = User.Identity.Name ;

            if (selectedQueryId.HasValue)
            {
                var selected = model.Queries.FirstOrDefault(q => q.ID == selectedQueryId.Value);
                if (selected == null)
                {
                    model.ErrorMessage = "Query not found.";
                    return View(model);
                }

                var connectionString = _config.GetConnectionString("TitiVateContext");
                if (string.IsNullOrEmpty(connectionString))
                {
                    model.ErrorMessage = "Connection string is missing.";
                    return View(model);
                }

                if (selected.Pros) // إجراء مخزن
                {
                    try
                    {
                        using var connection = new SqlConnection(connectionString);
                        using var command = new SqlCommand(selected.SqlQueryRun, connection);
                        command.CommandType = System.Data.CommandType.StoredProcedure;

                        await connection.OpenAsync();
                        await command.ExecuteNonQueryAsync();

                        // تسجيل تشغيل الإجراء
                        await _logService.LogChangesAsync(
                            oldData: null,
                            newData: null,
                            tableName: "RunPros",
                            keyValue: selected.ID.ToString(),
                            userName: userName,
                            actionType: "RunStoredProcedure"
                        );

                        var viewName = selected.Form ?? "DefaultStoredProcedureView";
                        return View(viewName, model);
                    }
                    catch (Exception ex)
                    {
                        model.ErrorMessage = ex.Message;
                        return View(model);
                    }
                }
                else // استعلام نصي عادي
                {
                    try
                    {
                        var dynamicTable = new DynamicTableModel();

                        using var connection = new SqlConnection(connectionString);
                        using var command = new SqlCommand(selected.SqlQueryRun, connection);
                        command.CommandType = System.Data.CommandType.Text;

                        await connection.OpenAsync();

                        using var reader = await command.ExecuteReaderAsync();

                        for (int i = 0; i < reader.FieldCount; i++)
                            dynamicTable.Columns.Add(reader.GetName(i));

                        while (await reader.ReadAsync())
                        {
                            var row = new Dictionary<string, object>();
                            foreach (var col in dynamicTable.Columns)
                                row[col] = reader[col];
                            dynamicTable.Rows.Add(row);
                        }

                        model.QueryResult = dynamicTable;

                        // تسجيل تشغيل الاستعلام النصي
                        await _logService.LogChangesAsync(
                            oldData: null,
                            newData: null,
                            tableName: "RunPros",
                            keyValue: selected.ID.ToString(),
                            userName: userName,
                            actionType: "RunQuery"
                        );
                    }
                    catch (Exception ex)
                    {
                        model.ErrorMessage = ex.Message;
                    }

                    return View(model);
                }
            }

            return View(model); // عرض الصفحة مع القائمة فقط إذا لم يختار استعلام
        }

        public async Task<IActionResult> CommissionDates()
        {
            //Log screen opening in WLog Change
            await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

            var setting = await _context.wSysSettings.FirstOrDefaultAsync();
            if (setting == null)
            {
                TempData["ErrorMessage"] = "Settings record not found.";
                return View(null);
            }



            return View(setting); // نرسل WSysSettings مباشرة
        }
        [HttpPost]
        public async Task<IActionResult> NextMonth(int id)
        {
            try
            {
                var setting = await _context.wSysSettings.FirstOrDefaultAsync(a => a.ID == id);
                if (setting == null)
                {
                    TempData["ErrorMessage"] = "Settings record not found.";
                    return RedirectToAction(nameof(CommissionDates));
                }

                // تسجيل فتح الصفحة
                await _logService.LogViewAsyncFull(
                    tableName: "New Month Commission Dates",
                    keyValue: setting.ID.ToString(),
                    userName: User.Identity.Name ,
                    recordTitle: "New Month Commission Dates"
                );

                // نسخة ثابتة من البيانات القديمة
                var old = new WSysSettings
                {
                    ID = setting.ID,
                    DateCommissionsStart = setting.DateCommissionsStart,
                    DateCommissionsEnd = setting.DateCommissionsEnd,
                    NextDateCommissionsStart = setting.NextDateCommissionsStart,
                    NextDateCommissionsEnd = setting.NextDateCommissionsEnd
                };

                // تحديث التواريخ الحالية إلى الشهر القادم
                setting.DateCommissionsStart = setting.NextDateCommissionsStart ?? new DateTime(setting.DateCommissionsStart.Value.Year, setting.DateCommissionsStart.Value.Month, 1).AddMonths(1);

                if (setting.NextDateCommissionsEnd.HasValue)
                    setting.DateCommissionsEnd = setting.NextDateCommissionsEnd;
                else
                {
                    var nextMonth = setting.DateCommissionsEnd.Value.AddMonths(1);
                    setting.DateCommissionsEnd = new DateTime(nextMonth.Year, nextMonth.Month, DateTime.DaysInMonth(nextMonth.Year, nextMonth.Month));
                }

                // تحديث الحقول المستقبلية
                setting.NextDateCommissionsStart = new DateTime(setting.DateCommissionsStart.Value.Year, setting.DateCommissionsStart.Value.Month, 1).AddMonths(1);
                var nextEndMonth = setting.DateCommissionsEnd.Value.AddMonths(1);
                setting.NextDateCommissionsEnd = new DateTime(nextEndMonth.Year, nextEndMonth.Month, DateTime.DaysInMonth(nextEndMonth.Year, nextEndMonth.Month));

                await _context.SaveChangesAsync();

                // تسجيل التغييرات
                await _logService.LogChangesAsync(
                    oldData: new
                    {
                        old.ID,
                        old.DateCommissionsStart,
                        old.DateCommissionsEnd,
                        old.NextDateCommissionsStart,
                        old.NextDateCommissionsEnd
                    },
                    newData: new
                    {
                        ID = setting.ID,
                        DateCommissionsStart = setting.DateCommissionsStart,
                        DateCommissionsEnd = setting.DateCommissionsEnd,
                        NextDateCommissionsStart = setting.NextDateCommissionsStart,
                        NextDateCommissionsEnd = setting.NextDateCommissionsEnd
                    },
                    tableName: "Settings",
                    keyValue: setting.ID.ToString(),
                    userName: User.Identity.Name ,
                    actionType: "Update"
                );

                TempData["SuccessMessage"] = "Commission dates updated successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error updating commission dates: " + ex.Message;
            }

            return RedirectToAction(nameof(CommissionDates));
        }



        public async Task<IActionResult> LogChange()
        {
            var logs = await _context.WLogChange
                .OrderByDescending(l => l.ChangeDate)
                .ToListAsync();
            return View(logs);
        }
        public async Task<IActionResult> LoginLog()
        {
            var logs = await _context.WLoginLog
                                     .OrderByDescending(l => l.LoginTime)
                                     .ToListAsync();
            return View(logs);
        }
    }
}
