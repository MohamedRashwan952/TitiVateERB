// Models/WReport.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TitiVat.Models
{
    public class WRep
    {
        [Key]
        public int ID { get; set; }
        public string RepCode { get; set; }
        public string RepNameAR { get; set; }
        public string RepNameEN { get; set; }
        public string RepDesAR { get; set; }
        public string RepDesEN { get; set; }
        public int CategoryID { get; set; }
        [ForeignKey("CategoryID")]
        public WRepCat Category { get; set; }
        public string FileName { get; set; }
        public bool Active { get; set; }
        public string Query { get; set; }
    }
}