using System.ComponentModel.DataAnnotations.Schema;
using TitiVat.Entities;

namespace TitiVat.Models
{
    public class Profile
    {
        public int ID { get; set; }
        public int TCN { get; set; }
        public string Name { get; set; }
        public string EName { get; set; }
        public DateTime? BirthDate { get; set; }
        public int? Gender { get; set; }
        public int? MaritalStatus { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public DateTime? HiringDate { get; set; }
        public int? JobTitle { get; set; }
        public int? Department { get; set; }
        public int? Division { get; set; }
        public int? Status { get; set; }
        public int? Branch { get; set; }
        public int? WorkPlace { get; set; }
        public int? Section { get; set; }
        public int? Position { get; set; }
        public int? JobCategory { get; set; }
        public int? JobType { get; set; }
        public int? Company { get; set; }
        public int? SocialStatus { get; set; }
        public int? NoKids { get; set; }
        public int? Religion { get; set; }
        public string FileNo { get; set; }
        public int? Nationality { get; set; }
        public string NationalID { get; set; }
        public DateTime? NationalIDIssueDate { get; set; }
        public DateTime? NationalIDEndDate { get; set; }
        public string Passport { get; set; }
        public DateTime? PassportIssueDate { get; set; }
        public DateTime? PassportEndDate { get; set; }
        public int? ResidencyType { get; set; }
        public DateTime? ResidencyEndDate { get; set; }
        public DateTime? ResidencyIssueDate { get; set; }
        public bool? Active { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? LastUpdate { get; set; }
        public byte[]? Logo { get; set; }
        [NotMapped]
        public IFormFile? File { get; set; }



        [ForeignKey("Branch")]
        public ZBranch? BranchDB { get; set; }

        [ForeignKey("Department")]
        public ZDepartment? DepartmentDB { get; set; }

        [ForeignKey("Division")]
        public ZDivision? DivisionDB { get; set; }

        [ForeignKey("Company")]
        public ZEmpCompany? CompanyDB { get; set; }

        [ForeignKey("Status")]
        public ZEmpStatus? StatusDB { get; set; }

        [ForeignKey("Gender")]
        public ZGender? GenderDB { get; set; }

        [ForeignKey("JobCategory")]
        public ZJobCategory? JobCategoryDB { get; set; }

        [ForeignKey("JobTitle")]
        public ZJobTitle? JobTitleDB { get; set; }

        [ForeignKey("JobType")]
        public ZJobType? JobTypeDB { get; set; }

        [ForeignKey("MaritalStatus")]
        public ZMaritalStatus? MaritalStatusDB { get; set; }

        [ForeignKey("Nationality")]
        public ZNationality? NationalityDB { get; set; }

        [ForeignKey("Position")]
        public ZPosition? PositionDB { get; set; }

        [ForeignKey("Religion")]
        public ZReligion? ReligionDB { get; set; }

        [ForeignKey("Section")]
        public ZSection? SectionDB { get; set; }

        [ForeignKey("SocialStatus")]
        public ZSocialStatus? SocialStatusDB { get; set; }

        [ForeignKey("WorkPlace")]
        public ZWorkPlace? WorkPlaceDB { get; set; }
    }
}
