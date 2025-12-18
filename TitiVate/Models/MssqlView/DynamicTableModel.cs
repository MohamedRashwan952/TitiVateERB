namespace TitiVat.Models
{
    public class WebViwe
    {
        public int ID { get; set; }
        public string? Form { get; set; }
        public string? EDes { get; set; }
        public string? Des { get; set; }
        public string? SqlQuery { get; set; }
        public string? ESqlQuery { get; set; }
        public DateTime? CreatedAt { get; set; }
        public bool? Active { get; set; }
        public string? SqlQueryRun { get; set; }
        public string? ESqlQueryRun { get; set; }
        public bool Pros { get; set; }
        public int ViweIN { get; set; }

    }
    public class DynamicTableModel
    {
        public List<string> Columns { get; set; } = new();
        public List<Dictionary<string, object>> Rows { get; set; } = new();
    }

    public class RunQueryViewModel
    {
        public int? SelectedQueryId { get; set; }
        public List<WebViwe> Queries { get; set; } = new();
        public DynamicTableModel QueryResult { get; set; } = new();
        public string? ErrorMessage { get; set; }
        public string? ExecutedSqlQueryText { get; set; }  // جديد
    }

}
