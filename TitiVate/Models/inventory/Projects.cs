using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TitiVat.Models.inventory
{
    public class Projects
    {
        [Key]
        public int ID { get; set; }
        public string? Des { get; set; }
        public string? EDes { get; set; }
        public string? Description { get; set; }
        public string? Address { get; set; }
        public int? Location { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? TotalUnits { get; set; }
        public int? DeveloperCompany { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? LastUpdate { get; set; }
        public bool Show { get; set; }
        [ForeignKey(nameof(Location))]
        public Location? LocationDB { get; set; }
        [ForeignKey(nameof(DeveloperCompany))]
        public DeveloperCompany? DevComDB { get; set; }
        public decimal SalesDirectRate              { get; set; }
        public decimal SalesDirectPer              { get; set; }
        public decimal SalesManagerDirectRate      { get; set; }
        public decimal SalesManagerDirectPer       { get; set; }
        public decimal HeadOfSalesDirectRate       { get; set; }
        public decimal HeadOfSalesDirectPer        { get; set; }
        public decimal OperationDirectRate         { get; set; }
        public decimal OperationDirectPer          { get; set; }
        public decimal SalesInDirectRate           { get; set; }
        public decimal SalesInDirectPer           { get; set; }
        public decimal SalesManagerInDirectRate   { get; set; }
        public decimal SalesManagerInDirectPer    { get; set; }
        public decimal HeadOfSalesInDirectRate    { get; set; }
        public decimal HeadOfSalesInDirectPer     { get; set; }
        public decimal OperationInDirectRate      { get; set; }
        public decimal OperationInDirectPer       { get; set; }
        public decimal BrokerCompanyInDirectRate  { get; set; }
        public decimal BrokerCompanyInDirectPer   { get; set; }
        public decimal SalesIncentiveInDirectRate { get; set; }
        public decimal SalesIncentiveInDirectPer  { get; set; }
        public decimal TeamLeaderInDirectRate     { get; set; }
        public decimal TeamLeaderInDirectPer      { get; set; }

    }
}
