using System;
using System.ComponentModel.DataAnnotations;

namespace TitiVat.Models
{
    public abstract class ZTable
    {
        [Key]
        public int ID { get; set; }
        public int? Code { get; set; }
        [StringLength(50)]
        public string? Des { get; set; }
        [StringLength(50)]
        public string? EDes { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? LastUpdate { get; set; }
        public bool Show { get; set; }
        public bool DeleteRow { get; set; }
    }
    // الفروع
    public class ZBranch : ZTable { }

    // الأقسام
    public class ZDepartment : ZTable { }

    // الإدارات
    public class ZDivision : ZTable { }

    // الشركات
    public class ZEmpCompany : ZTable { }

    // الحالة الوظيفية
    public class ZEmpStatus : ZTable { }

    // الجنس
    public class ZGender : ZTable { }

    // تصنيف الوظيفة
    public class ZJobCategory : ZTable { }

    // المسمى الوظيفي
    public class ZJobTitle : ZTable { }

    // نوع الوظيفة
    public class ZJobType : ZTable { }

    // الحالة الاجتماعية
    public class ZMaritalStatus : ZTable { }

    // الجنسية
    public class ZNationality : ZTable { }

    // الدرجة / المرتبة
    public class ZPosition : ZTable { }

    // الديانة
    public class ZReligion : ZTable { }

    // القسم / الشعبة
    public class ZSection : ZTable { }

    // الحالة الاجتماعية الثانية (مثلاً دعم اجتماعي)
    public class ZSocialStatus : ZTable { }

    // مكان العمل
    public class ZWorkPlace : ZTable { }
}
