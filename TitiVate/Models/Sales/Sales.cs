using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace TitiVat.Models
{
    public class Sales
    {
        [Key]
        public int ID { get; set; }
        public string? Des { get; set; }
        public string? EDes { get; set; }
        public int? Job { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public int? ReportingManager { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? LastUpdate { get; set; }
        public bool Show { get; set; }
        [ForeignKey(nameof(Job))]
        public JobSales? JobSalesDB { get; set; }
        [ForeignKey(nameof(ReportingManager))]
        public ReportingManager? ReportingManagerDB { get; set; }
        public byte[]? Logo { get; set; }
        [NotMapped]
        public IFormFile? File { get; set; }
    }
}
