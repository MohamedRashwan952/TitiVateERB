using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Reflection;
using System.Threading.Tasks;
using TitiVat.Data;
using TitiVat.Models;

public interface ILogChangeService
{
    Task LogChangesAsync(object oldData, object newData, string tableName, string keyValue, string userName, string actionType);

    Task LogViewAsync(string tableName, string keyValue, string userName);

    Task LogViewAsyncFull(string tableName, string keyValue, string userName,
                          string? recordTitle = null,
                          string? moduleName = null,
                          string? ipAddress = null,
                          string? deviceInfo = null,
                          string? userId = null);

    Task LogLoginAsync(string userName, string userId, string ipAddress,
                       string browser, string browserVersion, string os,
                       string deviceType, string sessionId);

    Task LogLogoutAsync(string sessionId);
}

public class LogChangeService : ILogChangeService
{
    private readonly IConfiguration _configuration;
    private readonly TitiVateContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public LogChangeService(TitiVateContext context,
                            IHttpContextAccessor httpContextAccessor,
                            IConfiguration configuration)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _configuration = configuration;
    }

    private object SafeValue(string? value, string defaultValue = "System")
        => string.IsNullOrEmpty(value) ? defaultValue : value;

    // ==================== Log Changes (Insert/Update/Delete) ====================
    public async Task LogChangesAsync(object oldData, object newData, string tableName, string keyValue, string userName, string actionType)
    {
        var connectionString = _configuration.GetConnectionString("TitiVateContext");
        using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        var oldProps = oldData?.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var newProps = newData?.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

        if (newProps != null)
        {
            foreach (var prop in newProps)
            {
                var oldVal = oldProps?.FirstOrDefault(p => p.Name == prop.Name)?.GetValue(oldData)?.ToString();
                var newVal = prop.GetValue(newData)?.ToString();

                if (oldVal != newVal) // سجل بس التغيير
                {
                    using var cmd = new SqlCommand(@"
                        INSERT INTO WLogChange
                        (TableName, KeyValue, ActionType, UserName, ColumnName, OldValue, NewValue)
                        VALUES
                        (@TableName, @KeyValue, @ActionType, @UserName, @ColumnName, @OldValue, @NewValue)
                    ", connection);

                    cmd.Parameters.AddWithValue("@TableName", tableName ?? "Unknown");
                    cmd.Parameters.AddWithValue("@KeyValue", keyValue ?? "-");
                    cmd.Parameters.AddWithValue("@ActionType", actionType ?? "Update");
                    cmd.Parameters.AddWithValue("@UserName", SafeValue(userName));
                    cmd.Parameters.AddWithValue("@ColumnName", prop.Name);
                    cmd.Parameters.AddWithValue("@OldValue", (object?)oldVal ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@NewValue", (object?)newVal ?? DBNull.Value);

                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }
    }

    // ==================== Log View (Simple) ====================
    public async Task LogViewAsync(string tableName, string keyValue, string userName)
    {
        var connectionString = _configuration.GetConnectionString("TitiVateContext");
        using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        using var cmd = new SqlCommand(@"
            INSERT INTO WLogChange
            (TableName, KeyValue, ActionType, UserName, ColumnName, OldValue, NewValue)
            VALUES
            (@TableName, @KeyValue, @ActionType, @UserName, @ColumnName, @OldValue, @NewValue)
        ", connection);

        cmd.Parameters.AddWithValue("@TableName", tableName ?? "Unknown");
        cmd.Parameters.AddWithValue("@KeyValue", keyValue ?? "-");
        cmd.Parameters.AddWithValue("@ActionType", "View");
        cmd.Parameters.AddWithValue("@UserName", SafeValue(userName));
        cmd.Parameters.AddWithValue("@ColumnName", "OpenPage");
        cmd.Parameters.AddWithValue("@OldValue", DBNull.Value);
        cmd.Parameters.AddWithValue("@NewValue", DBNull.Value);

        await cmd.ExecuteNonQueryAsync();
    }

    // ==================== Log View (Full Details) ====================
    public async Task LogViewAsyncFull(string tableName, string keyValue, string userName,
                                       string? recordTitle = null, string? moduleName = null,
                                       string? ipAddress = null, string? deviceInfo = null,
                                       string? userId = null)
    {
        var connectionString = _configuration.GetConnectionString("TitiVateContext");
        using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        using var cmd = new SqlCommand(@"
            INSERT INTO WLogChange
            (TableName, KeyValue, ActionType, UserName, ColumnName, OldValue, NewValue,
             RecordTitle, ModuleName, IPAddress, DeviceInfo, UserId)
            VALUES
            (@TableName, @KeyValue, @ActionType, @UserName, @ColumnName, @OldValue, @NewValue,
             @RecordTitle, @ModuleName, @IPAddress, @DeviceInfo, @UserId)
        ", connection);

        cmd.Parameters.AddWithValue("@TableName", tableName ?? "Unknown");
        cmd.Parameters.AddWithValue("@KeyValue", keyValue ?? "-");
        cmd.Parameters.AddWithValue("@ActionType", "View");
        cmd.Parameters.AddWithValue("@UserName", SafeValue(userName));
        cmd.Parameters.AddWithValue("@ColumnName", "OpenPage");
        cmd.Parameters.AddWithValue("@OldValue", DBNull.Value);
        cmd.Parameters.AddWithValue("@NewValue", DBNull.Value);
        cmd.Parameters.AddWithValue("@RecordTitle", (object?)recordTitle ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@ModuleName", (object?)moduleName ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@IPAddress", (object?)ipAddress ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@DeviceInfo", (object?)deviceInfo ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@UserId", (object?)userId ?? DBNull.Value);

        await cmd.ExecuteNonQueryAsync();
    }

    // ==================== Log Login ====================
    public async Task LogLoginAsync(string userName, string userId, string ipAddress,
                                    string browser, string browserVersion, string os,
                                    string deviceType, string sessionId)
    {
        var connectionString = _configuration.GetConnectionString("TitiVateContext");
        using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        using var cmd = new SqlCommand(@"
            INSERT INTO WLoginLog
            (UserName, UserID, LoginTime, IPAddress, Browser, BrowserVersion, OS, DeviceType, ActionType, SessionID)
            VALUES
            (@UserName, @UserID, @LoginTime, @IPAddress, @Browser, @BrowserVersion, @OS, @DeviceType, @ActionType, @SessionID)
        ", connection);

        cmd.Parameters.AddWithValue("@UserName", SafeValue(userName));
        cmd.Parameters.AddWithValue("@UserID", int.TryParse(userId, out int id) ? (object)id : DBNull.Value);
        cmd.Parameters.AddWithValue("@LoginTime", DateTime.Now);
        cmd.Parameters.AddWithValue("@IPAddress", (object?)ipAddress ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Browser", (object?)browser ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@BrowserVersion", (object?)browserVersion ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@OS", (object?)os ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@DeviceType", (object?)deviceType ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@ActionType", "Login");
        cmd.Parameters.AddWithValue("@SessionID", sessionId ?? Guid.NewGuid().ToString());

        await cmd.ExecuteNonQueryAsync();
    }

    // ==================== Log Logout ====================
    public async Task LogLogoutAsync(string sessionId)
    {
        var connectionString = _configuration.GetConnectionString("TitiVateContext");
        using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        using var cmd = new SqlCommand(@"
            UPDATE WLoginLog
            SET LogoutTime = @LogoutTime,
                LoginDuration = DATEDIFF(SECOND, LoginTime, @LogoutTime),
                ActionType = 'Logout'
            WHERE SessionID = @SessionID AND ActionType = 'Login'
        ", connection);

        cmd.Parameters.AddWithValue("@LogoutTime", DateTime.Now);
        cmd.Parameters.AddWithValue("@SessionID", sessionId ?? "");

        await cmd.ExecuteNonQueryAsync();
    }


}
