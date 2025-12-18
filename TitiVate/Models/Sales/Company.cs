using Humanizer.Localisation.Formatters;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Drawing;

namespace TitiVat.Models
{
    //    [Index(nameof(TaxNumber), IsUnique = true)]
    //    [Index(nameof(TradeName), IsUnique = true)]
    //    [Index(nameof(CommercialRegister), IsUnique = true)]
    //    [Index(nameof(Fax), IsUnique = true)]
    //    [Index(nameof(Phone), IsUnique = true)]
    //    [Index(nameof(Phone1), IsUnique = true)]
    //    [Index(nameof(Phone2), IsUnique = true)]
    //    [Index(nameof(Phone4), IsUnique = true)]
    //    [Index(nameof(WebSite), IsUnique = true)]


    public class Company
    {
        [Key]
        public int ID { get; set; }
        public string? Des { get; set; }
        public string? EDes { get; set; }
        public string? TradeName { get; set; }
        public int? TaxNumber { get; set; }
        public int? CommercialRegister { get; set; }
        public string? Address { get; set; }
        public string? Fax { get; set; }
        public string? EmpName { get; set; }
        public string? JobTitle { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? EmpName1 { get; set; }
        public string? JobTitle1 { get; set; }
        public string? Email1 { get; set; }
        public string? Phone1 { get; set; }
        public string? EmpName2 { get; set; }
        public string? JobTitle2 { get; set; }
        public string? Email2 { get; set; }
        public string? Phone2 { get; set; }
        public string? EmpName3 { get; set; }
        public string? JobTitle3 { get; set; }
        public string? Email3 { get; set; }
        public string? Phone3 { get; set; }
        public string? WebSite { get; set; }
        public string? Facebook { get; set; }
        public string? Instagram { get; set; }
        public string? TikTok { get; set; }
        public string? Snapchat { get; set; }
        public string? LinkedIn { get; set; }
        public string? X { get; set; }
        public int? NoEmployees { get; set; }
        public string? YearEstablishment { get; set; }
        public bool Active { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? LastUpdate { get; set; }
        public byte[]? Logo { get; set; }
        [NotMapped]
        public IFormFile? File { get; set; }


    }
    public class CompanyPagedViewModel
    {
        public Company Company { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int StartPage { get; set; }
        public int EndPage { get; set; }
    }

}
