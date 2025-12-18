using Mono.TextTemplating;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using System.Collections.Generic;

namespace TitiVat.Models.inventory
{
    public class Inventorys
    {
        public int ID { get; set; }
        public int Project { get; set; }
        public string? UnitCode { get; set; }
        public int? StatusInventory { get; set; }
        public int? Floor { get; set; }
        public int? Activity { get; set; }
        public string? GrossArea { get; set; }
        public decimal? TargetPriceSqM { get; set; }
        public decimal? TotalTargetPriceSqM { get; set; }
        public int? Phases { get; set; }
        public decimal? OriginalPrice { get; set; }
        public decimal? DiscountRate { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? PriceAfterDiscount { get; set; }
        public decimal? PriceSale { get; set; }
        public int SellesSale { get; set; }
        public int CompanySales { get; set; }

        public string? Note { get; set; }
        public string? Description { get; set; }
        public bool? Active { get; set; } 

        public DateTime? DateSale { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? LastUpdate { get; set; }
        [ForeignKey(nameof(Phases))]
        public Phases? PhasesDB { get; set; }
        [ForeignKey(nameof(Activity))]
        public Activityes? ActivityDB { get; set; }

        [ForeignKey(nameof(Floor))]
        public Floor? FloorDB { get; set; }

        [ForeignKey(nameof(StatusInventory))]
        public StatusInventory? StatusInventoryDB { get; set; }

        [ForeignKey(nameof(Project))]
        public Projects? ProjectDB { get; set; }
        [ForeignKey(nameof(SellesSale))]
        public Sales? salesDB { get; set; }
        [ForeignKey(nameof(CompanySales))]
        public Company? companysalesDB { get; set; }
    }

    public class Commission
    {
        public int ID { get; set; }
        public int? ProjectsID { get; set; }
        public int? InventoryID { get; set; }
        public decimal? UnitPriceSale { get; set; }
        public int? SellesSale { get; set; }
        public int? CompanySales { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? LastUpdate { get; set; }
        public bool? Show { get; set; }
        public decimal? SalesDirectRate { get; set; }
        public decimal? SalesDirectComm { get; set; }
        public decimal? SalesManagerDirectRate { get; set; }
        public decimal? SalesManagerDirectComm { get; set; }
        public decimal? HeadOfSalesDirectRate { get; set; }
        public decimal? HeadOfSalesDirectComm { get; set; }
        public decimal? OperationDirectRate { get; set; }
        public decimal? OperationDirectComm { get; set; }
        public decimal? SalesInDirectRate { get; set; }
        public decimal? SalesInDirectComm { get; set; }
        public decimal? SalesManagerInDirectRate { get; set; }
        public decimal? SalesManagerInDirectComm { get; set; }
        public decimal? HeadOfSalesInDirectRate { get; set; }
        public decimal? HeadOfSalesInDirectComm { get; set; }
        public decimal? OperationInDirectRate { get; set; }
        public decimal? OperationInDirectComm { get; set; }
        public decimal? BrokerCompanyInDirectRate { get; set; }
        public decimal? BrokerCompanyInDirectComm { get; set; }
        public decimal? SalesIncentiveInDirectRate { get; set; }
        public decimal? SalesIncentiveInDirectComm { get; set; }
        public decimal? TeamLeaderInDirectRate { get; set; }
        public decimal? TeamLeaderInDirectComm { get; set; }

        [ForeignKey(nameof(ProjectsID))]
        public Projects? ProjectsDB { get; set; }
        [ForeignKey(nameof(InventoryID))]
        public Inventorys? InventoryDB { get; set; }

    }



    public class ProjectViewModel
    {
        public string? ProjectName { get; set; }
        public ProjectRates? Rates { get; set; }
        public List<UnitHeaderViewModel> UnitHeaders { get; set; } = new();
        public List<UnitCommissionViewModel> UnitCommissions { get; set; } = new();
    }

    public class ProjectRates
    {
        public string? SalesDirect { get; set; }
        public string? SalesManagerDirect { get; set; }
        public string? HeadOfSalesDirect { get; set; }
        public string? OperationDirect { get; set; }
        public string? SalesInDirect { get; set; }
        public string? SalesManagerInDirect { get; set; }
        public string? HeadOfSalesInDirect { get; set; }
        public string? OperationInDirect { get; set; }
        public string? BrokerCompanyInDirect { get; set; }
        public string? SalesIncentiveInDirect { get; set; }
        public string? TeamLeaderInDirect { get; set; }
    }

    public class UnitHeaderViewModel
    {
        public string? UnitCode { get; set; }
        public string? Floor { get; set; }
        public string? Phases { get; set; }
        public decimal? OriginalPrice { get; set; }
        public decimal? PriceAfterDiscount { get; set; }
        public decimal? PriceSale { get; set; }
        public DateTime? DateSale { get; set; }
        public string? SalesName { get; set; }
        public string? SalesJob { get; set; }
        public string? ManagerName { get; set; }
        public string? CompanyName { get; set; }
        public string? ManagerCompanyName { get; set; }
        public string? ManagerCompanyPhone { get; set; }
    }

    public class UnitCommissionViewModel
    {
        public string? UnitCode { get; set; }
        public decimal PriceSale { get; set; }
        public DateTime? DateSale { get; set; }
        public string? SalesName { get; set; }
        public string? SalesJob { get; set; }
        public string? ManagerName { get; set; }
        public string? CompanyName { get; set; }

        public decimal? SalesDirectRate { get; set; }
        public decimal? SalesDirectComm { get; set; }
        public decimal? SalesManagerDirectRate { get; set; }
        public decimal? SalesManagerDirectComm { get; set; }
        public decimal? HeadOfSalesDirectRate { get; set; }
        public decimal? HeadOfSalesDirectComm { get; set; }
        public decimal? OperationDirectRate { get; set; }
        public decimal? OperationDirectComm { get; set; }
        public decimal? SalesInDirectRate { get; set; }
        public decimal? SalesInDirectComm { get; set; }
        public decimal? SalesManagerInDirectRate { get; set; }
        public decimal? SalesManagerInDirectComm { get; set; }
        public decimal? HeadOfSalesInDirectRate { get; set; }
        public decimal? HeadOfSalesInDirectComm { get; set; }
        public decimal? OperationInDirectRate { get; set; }
        public decimal? OperationInDirectComm { get; set; }
        public decimal? BrokerCompanyInDirectRate { get; set; }
        public decimal? BrokerCompanyInDirectComm { get; set; }
        public decimal? SalesIncentiveInDirectRate { get; set; }
        public decimal? SalesIncentiveInDirectComm { get; set; }
        public decimal? TeamLeaderInDirectRate { get; set; }
        public decimal? TeamLeaderInDirectComm { get; set; }
    }
    public class ErrorProject
    {
        public int? ProjectID { get; set; }
        public string? ProjectName { get; set; }
        public string? Issue { get; set; }

        // خاصية تعرض اسم المشروع أو قيمة افتراضية لو null أو فارغ
        public string DisplayProjectName => string.IsNullOrWhiteSpace(ProjectName) ? "Unknown Project" : ProjectName;
    }



}
