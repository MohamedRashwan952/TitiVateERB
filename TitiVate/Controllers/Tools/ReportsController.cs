using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Reporting.NETCore;
using Microsoft.SqlServer.Server;
using System.Data;
using TitiVat.Data;
using TitiVat.Models;

public class ReportsController : Controller
{
    private readonly TitiVateContext _context;
    private readonly ILogChangeService _logService;
    public ReportsController(TitiVateContext context, ILogChangeService logService)
    {
        _context = context;
        _logService = logService;
    }
    [Authorize]
    // صفحة Index: عرض التصنيفات والتقارير
    public async Task<IActionResult> Index()
    {
        //Log screen opening in WLog Change
        await _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName,"0",User?.Identity?.Name ,"View " + ControllerContext.ActionDescriptor.ControllerName + " Data",ControllerContext.ActionDescriptor.ControllerName,null,null,null );
        var categories = await _context.WRepCat
                                .Include(c => c.wRep)
                                .Where(c => c.Active)
                                .ToListAsync();
        return View(categories);
    }
    [Authorize]
    public IActionResult ExportReport(string fileName, string format = "PDF")
    {
        //Log screen opening in WLog Change
         _logService.LogViewAsyncFull(ControllerContext.ActionDescriptor.ControllerName, "0", User?.Identity?.Name , "View " + ControllerContext.ActionDescriptor.ControllerName + " Data", ControllerContext.ActionDescriptor.ControllerName, null, null, null);

        if (string.IsNullOrEmpty(fileName))
            return BadRequest("Report file name is required.");

        string reportPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Rep", fileName);
        if (!System.IO.File.Exists(reportPath))
            return NotFound("Report file not found.");

        var settings = _context.wSysSettings.FirstOrDefault();
        if (settings == null) return BadRequest("WSysSettings not found.");

        string connStr = $"Server={settings.SerNa};Database={settings.DbNa};User Id={settings.U};Password={settings.Pass};TrustServerCertificate={settings.Integ};";

        // جلب استعلام التقرير من WRep
        var reportInfo = _context.WRep.FirstOrDefault(r => r.FileName == fileName);
        if (reportInfo == null) return BadRequest("Report info not found.");

        string query = string.IsNullOrEmpty(reportInfo.Query)
                       ? "SELECT * FROM WRep WHERE FileName=@FileName"
                       : reportInfo.Query;

        DataTable dt = new DataTable();
        using (var conn = new SqlConnection(connStr))
        using (var cmd = new SqlCommand(query, conn))
        using (var da = new SqlDataAdapter(cmd))
        {
            if (query.Contains("@FileName"))
                cmd.Parameters.AddWithValue("@FileName", fileName);

            da.Fill(dt);
        }

        if (dt.Rows.Count == 0)
            return BadRequest("No data found for this report.");
        LocalReport localReport = new LocalReport();
        localReport.ReportPath = reportPath;
        localReport.DataSources.Clear();
        localReport.DataSources.Add(new ReportDataSource("DataSet1", dt));
        string mimeType = "";
        string fileExt = "";
        var bytes = localReport.Render(format, null, out mimeType, out _, out fileExt, out _, out _);
        return File(bytes, mimeType, $"{System.IO.Path.GetFileNameWithoutExtension(fileName)}.{fileExt}");
    }
}
