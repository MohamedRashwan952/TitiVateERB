using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TitiVat.Models
{
    public class BrokersData
    {
        [Key]
        public int ID { get; set; }
        public int? Company { get; set; }
        public int? Sales { get; set; }
        public int? Stauts { get; set; }
        public int? CaseLabels { get; set; }
        public int? OrientationStatus { get; set; }
        public DateTime? DateVisit { get; set; }
        public string? NOTE { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? LastUpdate { get; set; }

        [ForeignKey(nameof(Company))]
        public Company? companyDB { get; set; }

        [ForeignKey(nameof(Sales))]
        public Sales? salesDB { get; set; }

        [ForeignKey(nameof(Stauts))]
        public Stauts? stautsDB { get; set; }

        [ForeignKey(nameof(CaseLabels))]
        public CaseLabel? CaseLabelDB { get; set; }
        [ForeignKey(nameof(OrientationStatus))]
        public OrientationStatuses? OrientationStatuDB { get; set; }
    }
}
