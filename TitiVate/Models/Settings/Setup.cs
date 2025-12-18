using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace TitiVat.Models
{
    public class WXSetGr
    {
        public int ID { get; set; }
        public string? Des { get; set; }
        public string? EDes { get; set; }
        public int SortOrder { get; set; }
        public List<WXSet>? WXSets { get; set; } // علاقة 1 إلى متعدد
    }

    public class WXSet
    {
        public int ID { get; set; }
        public string? Des { get; set; }
        public string? EDes { get; set; }
        public string? AspAr { get; set; }
        public string? AspCont { get; set; }
        public string? AspAc { get; set; }
        public string? IconClass { get; set; }
        public bool ShowInMenu { get; set; }
        public int SortOrder { get; set; }
        public int GroupID { get; set; }
        public int RowCoun { get; set; }
        public WXSetGr? Group { get; set; }
    }


}
