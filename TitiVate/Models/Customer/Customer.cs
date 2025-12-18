using Mono.TextTemplating;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Metrics;

namespace TitiVat.Models
{
    public class Customers
    {
        public int ID { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? EName { get; set; }
        public int? Title { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public int? Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public int? MaritalStatus { get; set; }
        public string? NationalID { get; set; }
        public string? PassportNumber { get; set; }
        public byte[]? Logo { get; set; }
        public int? Language { get; set; }
        public int? LivesIn { get; set; }
        public string? PrimaryEmail { get; set; }
        public string? SecondaryEmail { get; set; }
        public string? Phone { get; set; }
        public string? SecondaryPhone { get; set; }
        public string? Mobile { get; set; }
        public string? WhatsApp { get; set; }
        public string? Fax { get; set; }
        public string? Website { get; set; }
        public string? LinkedIn { get; set; }
        public string? Facebook { get; set; }
        public string? Twitter { get; set; }
        public string? Instagram { get; set; }
        public string? Telegram { get; set; }
        public string? TikTok { get; set; }
        public string? CompanyName { get; set; }
        public string? JobTitle { get; set; }
        public string? Department { get; set; }
        public string? Job { get; set; }
        public decimal? AnnualRevenue { get; set; }
        public int? NumberOfEmployees { get; set; }
        public string? TaxNumber { get; set; }
        public string? RegistrationNumber { get; set; }
        public string? Position { get; set; }
        public int? CustomerType { get; set; }
        public int? Source { get; set; }
        public int? CustomerStatus { get; set; }
        public int? Priority { get; set; }
        public int? RiskLevel { get; set; }
        public int? Segment { get; set; }
        public string? Tags { get; set; }
        public bool? IsSubscribed { get; set; }
        public string? PreferredContactMethod { get; set; }
        public string? SecondPreferredContactMethod { get; set; }
        public string? TherdPreferredContactMethod { get; set; }
        public string? LastCampaign { get; set; }
        public string? CampaignResponse { get; set; }
        public int? LeadScore { get; set; }
        public decimal? CreditLimit { get; set; }
        public decimal? CurrentBalance { get; set; }
        public string? PaymentTerms { get; set; }
        public int? Currency { get; set; }
        public int? PaymentMethod { get; set; }
        public int? AssignedTo { get; set; }
        public int? AccountManager { get; set; }
        public string? OwnerTeam { get; set; }
        public string? Region { get; set; }
        public string? Branch { get; set; }
        public string? Notes { get; set; }
        public string? Address { get; set; }
        public int? Country { get; set; }
        public int? City { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? LastUpdate { get; set; }

        [ForeignKey("Gender")]
        public ZGender? GenderDB { get; set; }
        [ForeignKey("MaritalStatus")]
        public ZMaritalStatus? MaritalStatusDB { get; set; }
        [ForeignKey("Language")]
        public ZLanguage? LanguageDB { get; set; }
        [ForeignKey("LivesIn")]
        public ZLivesIn? LivesInDB { get; set; }
        [ForeignKey("CustomerType")]
        public ZCustomerType? CustomerTypeDB { get; set; }
        [ForeignKey("Source")]
        public ZSource? SourceDB { get; set; }
        [ForeignKey("CustomerStatus")]
        public ZCustomerStatus? CustomerStatusDB { get; set; }
        [ForeignKey("Priority")]
        public ZPriority? PriorityDB { get; set; }
        [ForeignKey("RiskLevel")]
        public ZRiskLevel? RiskLevelDB { get; set; }
        [ForeignKey("Segment")]
        public ZSegment? SegmentDB { get; set; }
        [ForeignKey("Currency")]
        public ZCurrency? CurrencyDB { get; set; }
        [ForeignKey("PaymentMethod")]
        public ZPaymentMethod? PaymentMethodDB { get; set; }
        [ForeignKey("AssignedTo")]
        public Profile? ProfileDB { get; set; }
        [ForeignKey("AccountManager")]
        public Profile? ProfileDBAM { get; set; }
        [ForeignKey("Country")]
        public ZCountry? CountryDB { get; set; }
        [ForeignKey("City")]
        public ZCity? CityDB { get; set; }

        public ICollection<ZAccount> Accounts { get; set; }
    }
    public class CustomerAttachment
    {
        public int ID { get; set; }
        public int CustomerID { get; set; }
        public string? FileName { get; set; }
        public string? ContentType { get; set; }
        public string? FilePath { get; set; }
        public long? FileSizeBytes { get; set; }
        public int? UploadedByUserId { get; set; }
        public DateTime UploadedAt { get; set; }
        [ForeignKey("CustomerID")]
        public Customers? CustomerDB { get; set; }
    }
    public class CustomerDetailsViewModel
    {
        public Customers Customer { get; set; }
        public List<Customers> Customers { get; set; } = new();
        public List<CustomerAttachment> Attachments { get; set; } = new();
        public List<ZAccount> Accounts { get; set; } = new();
        public List<ZInstallment> Installments { get; set; } = new();
        public List<ZPayment> Payments { get; set; } = new();
        public List<SupportTicket> Tickets { get; set; } = new();
        public List<SupportTicketHistory> TicketHistory { get; set; } = new();
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public string? SearchTerm { get; set; }
    }
}
