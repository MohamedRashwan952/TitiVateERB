namespace TitiVat.Models
{
    public class WXCon
    {
        public int ID { get; set; }
        public string? Des { get; set; }
        public string? EDes { get; set; }
        public string? AspAr { get; set; }
        public string? AspCont { get; set; }
        public string? AspAc { get; set; }
        public string? IconClass { get; set; }
        public bool ShowInMenu { get; set; }
        public int SortOrder { get; set; }
        public int GroupID { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime LastUpdate { get; set; }

        public WXGroup? Group { get; set; }
    }

    public class WXGroup
    {
        public int ID { get; set; }
        public string? Des { get; set; }
        public string? EDes { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime LastUpdate { get; set; }

        public ICollection<WXCon>? WXCons { get; set; }
    }
    public class NavbarViewModel
    {
        public string UserName { get; set; } = "";
        public string UserImagePath { get; set; } = "";
        public string UserEmail { get; set; } = "";
        public string CurrentLang { get; set; } = "EN";
        public List<NavbarGroup> Groups { get; set; } = new();
    }

    public class NavbarGroup
    {
        public int GroupID { get; set; }
        public string GroupName { get; set; } = "";
        public List<NavbarLink> Links { get; set; } = new();
    }

    public class NavbarLink
    {
        public string Title { get; set; } = "";
        public string Area { get; set; } = "";
        public string Controller { get; set; } = "";
        public string Action { get; set; } = "";
        public string IconClass { get; set; } = ""; // مثال: "fas fa-home"
    }
}
