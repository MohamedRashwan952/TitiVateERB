using System.ComponentModel.DataAnnotations;

namespace TitiVat.Models
{
    public class WSysSettings
    {
        [Key]
        public int ID { get; set; }
        public int? StartEmpID { get; set; }
        public int? StartProCode { get; set; }
        public DateTime? DateCommissionsStart { get; set; }
        public DateTime? DateCommissionsEnd { get; set; }
        public DateTime? NextDateCommissionsStart { get; set; }
        public DateTime? NextDateCommissionsEnd { get; set; }
        [MaxLength(200)]
        public string? SerNa { get; set; }  // Server name
        [MaxLength(200)]
        public string? DbNa { get; set; }   // Database name
        [MaxLength(200)]
        public string? U { get; set; }      // Username
        [MaxLength(200)]
        public string? Pass { get; set; }   // Password (plain)
        public bool? Integ { get; set; }
        public string CompanyName { get; set; }
        public byte[] CompanyLogo { get; set; } // Image is represented as byte array
        public int? CompanyTaxNumber { get; set; }
        public int? CompanyCommercialRegister { get; set; }
        public string CompanyAddress { get; set; }
        public string CompanyFax { get; set; }
        public string CompanyEmail { get; set; }
        public string CompanyPhone { get; set; }
        public string CompanyEmail1 { get; set; }
        public string CompanyPhone1 { get; set; }
    }
}
