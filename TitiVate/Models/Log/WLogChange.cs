using System.ComponentModel.DataAnnotations;

namespace TitiVat.Models
{
    public class WLogChange
    {
        [Key]
        public int LogId { get; set; }
        public string? TableName { get; set; }
        public string? KeyValue { get; set; }
        public string? ActionType { get; set; }
        public string? UserName { get; set; }
        public DateTime? ChangeDate { get; set; }
        public string? ColumnName { get; set; }
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public string? OldValueAR { get; set; }
        public string? NewValueAR { get; set; }
        public string? OldValueEN { get; set; }
        public string? NewValueEN { get; set; }
        public string? RecordTitle { get; set; }
        public string? ModuleName { get; set; }
        public string? IPAddress { get; set; }
        public string? DeviceInfo { get; set; }
        public string? UserId { get; set; }
    }

}
