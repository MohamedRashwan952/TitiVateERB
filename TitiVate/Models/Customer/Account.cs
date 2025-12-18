using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TitiVat.Models
{
    public class ZPayment
    {
        public int ID { get; set; }
        public int AccountID { get; set; }
        public int? InstallmentID { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public int? PaymentMethod { get; set; }
        public string? ReceivedBy { get; set; }
        public string? Notes { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? LastUpdatedDate { get; set; }
        [ForeignKey("AccountID")]
        public ZAccount? AccountDB { get; set; }
        [ForeignKey("InstallmentID")]
        public ZInstallment? InstallmentDB { get; set; }
        [ForeignKey("PaymentMethod")]
        public ZPaymentMethod? PaymentMethodDB { get; set; }
    }
    public class ZInstallment
    {
        public int ID { get; set; }
        public int AccountID { get; set; }
        public int InstallmentNumber { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        public decimal? PaidAmount { get; set; }
        public decimal? RemainingAmount { get; set; }
        public int? InstallmentsStatus { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string? Notes { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? LastUpdatedDate { get; set; }
        [ForeignKey("AccountID")]
        public ZAccount? AccountDB { get; set; }
        [ForeignKey("InstallmentsStatus")]
        public ZInstallmentsStatus? InstallmentsStatusDB { get; set; }
    }
    public class ZAccount
    {
        public int ID { get; set; }
        public int CustomerID { get; set; }
        public string AccountNumber { get; set; }
        public int AccountType { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount { get; set; }
        public int AccountStatus { get; set; }

        public DateTime? IssueDate { get; set; }      // ← Nullable
        public DateTime? DueDate { get; set; }        // ← Nullable
        public string? Notes { get; set; }
        public DateTime? CreatedDate { get; set; }    // ← Nullable
        public DateTime? LastUpdatedDate { get; set; }// ← Nullable

        [ForeignKey("CustomerID")]
        public Customers CustomerDB { get; set; }
        [ForeignKey("AccountType")]
        public ZAccountType AccountTypeDB { get; set; }
        [ForeignKey("AccountStatus")]
        public ZAccountStatus AccountStatusDB { get; set; }
        public ICollection<ZInstallment> ZInstallments { get; set; }

    }
    public class SupportTicketHistory
    {
        public int ID { get; set; }
        public int TicketID { get; set; }
        public string? ChangeType { get; set; }
        public string? FieldName { get; set; }
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public string? Notes { get; set; }
        public int? ChangedBy { get; set; }
        public DateTime ChangedAt { get; set; }
        public string? SourceIP { get; set; }
        public string? UserAgent { get; set; }
        [ForeignKey("TicketID")]
        public SupportTicket? SupportTicketDB { get; set; }
    }
    public class SupportTicket
    {
        public int ID { get; set; }
        public int CustomerID { get; set; }
        public string? Subject { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
        public int? AssignedTo { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public DateTime? ResolvedDate { get; set; }
        public int? Channel { get; set; }
        public DateTime? SLADeadline { get; set; }
        public string? AttachmentPath { get; set; }
        public string? Notes { get; set; }
        [ForeignKey("CustomerID")]
        public Customers? CustomerDB { get; set; }
        [ForeignKey("Status")]
        public ZTicketsStatus? TicketsStatusDB { get; set; }
    }
    public class AccountInstallmentViewModel
    {
        public List<ZAccount> Accounts { get; set; } = new();
        public int SelectedAccountID { get; set; } // الحساب المختار
        public decimal InstallmentValue { get; set; } // قيمة القسط
    }
    // نموذج تحديث الأقساط
    public class UpdateMultipleInstallmentsModel
    {
        public int accountId { get; set; }
        public List<UpdateSingleInstallment> updates { get; set; }
    }

    public class UpdateSingleInstallment
    {
        public int id { get; set; }
        public decimal amount { get; set; }
        public string dueDate { get; set; }
    }
    public class FillInstallmentModel
    {
        public int AccountId { get; set; }
        public decimal InstallmentValue { get; set; }
        public DateTime StartDate { get; set; }
        public int IntervalMonths { get; set; } = 1;
    }

    

}
