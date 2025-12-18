using System.Data;
using Microsoft.Data.SqlClient;

public static class DBHelper
{
    public static DataTable GetReportData(string connStr, string query, params SqlParameter[] parameters)
    {
        DataTable dt = new DataTable();
        using (var conn = new SqlConnection(connStr))
        using (var cmd = new SqlCommand(query, conn))
        using (var da = new SqlDataAdapter(cmd))
        {
            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            da.Fill(dt);
        }
        return dt;
    }
}
