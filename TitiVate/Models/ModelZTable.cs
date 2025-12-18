using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;

namespace TitiVat.Models
{
    public class ModelZTablesh
    {
        public string? Des { get; set; }
        public string? EDes { get; set; }
        public bool Show { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? LastUpdate { get; set; }

    }
    [Table("ZActivity")]
    public class Activityes : ModelZTablesh 
    {
        [Key]
        public int ID { get; set; }
        public int CountINV { get; set; }
    }
    [Table("ZCaseLabel")]
    public class CaseLabel : ModelZTablesh 
    {
        [Key]
        public int ID { get; set; }
    }
    [Table("ZDeveloperCompany")]
    public class DeveloperCompany : ModelZTablesh 
    {
        [Key]
        public int ID { get; set; }
    }
    [Table("ZFloor")]
    public class Floor : ModelZTablesh 
    {
        [Key]
        public int ID { get; set; }
        public int CountINV { get; set; }
    }
    [Table("ZJobSales")]
    public class JobSales : ModelZTablesh 
    {
        [Key]
        public int ID { get; set; }
    }
    [Table("ZLocation")]
    public class Location : ModelZTablesh 
    {
        [Key]
        public int ID { get; set; }
    }
    [Table("ZOrientationStatuses")]
    public class OrientationStatuses : ModelZTablesh 
    {
        [Key]
        public int ID { get; set; }
    }
    [Table("ZPhases")]
    public class Phases : ModelZTablesh 
    {
        [Key]
        public int ID { get; set; }
        public int CountINV { get; set; }

    }
    [Table("ZReportingManager")]
    public class ReportingManager : ModelZTablesh 
    {
        [Key]
        public int ID { get; set; }
    }
    [Table("ZStatusInventory")]
    public class StatusInventory : ModelZTablesh 
    {
        [Key]
        public int ID { get; set; }
        public int CountINV { get; set; }
    }
    [Table("ZStauts")]
    public class Stauts : ModelZTablesh 
    {
        [Key]
        public int ID { get; set; }
    }

}
