namespace TitiVat.Models
{
    public class InventoryPhasesByProjectVM
    {
        public string Project { get; set; }
        public List<PhaseCount> Phases { get; set; }
    }

    public class PhaseCount
    {
        public string Phase { get; set; }
        public int Count { get; set; }
    }
    public class ProjectPhaseStatusSummaryVM
    {
        public string Project { get; set; }
        public int PhaseCount { get; set; }
        public int StatusCount { get; set; }
    }
    public class ProjectGroupChartVM
    {
        public string Project { get; set; }
        public string GroupType { get; set; } // Status | Phase | Activity
        public string GroupName { get; set; } // اسم الحالة أو المرحلة أو النشاط
        public int Count { get; set; }
    }
    public class SalesByMonthViewModel
    {
        public string Project { get; set; }
        public int Month { get; set; }
        public int Units { get; set; }
        public decimal TotalSale { get; set; }
    }
    public class SalesByYearViewModel
    {
        public string Project { get; set; }
        public int Year { get; set; }
        public int Units { get; set; }
        public decimal TotalSale { get; set; }
    }

}
