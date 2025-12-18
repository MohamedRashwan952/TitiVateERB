namespace TitiVat.Models
{
    public class WUG
    {
        public int ID { get; set; }
        public string? GName { get; set; }
        public string? Description { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? LastUpdate { get; set; }
        public bool? Show { get; set; }
    }

    public class WUGM
    {
        public int ID { get; set; }
        public int UId { get; set; }
        public int GId { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? LastUpdate { get; set; }
        public bool? Show { get; set; }
    }

    public class WPer
    {
        public int ID { get; set; }
        public string? PerName { get; set; }
        public string? Description { get; set; }
        public string? ControllerName { get; set; }
        public string? ActionName { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? LastUpdate { get; set; }
        public bool? Show { get; set; }
    }

    public class WGPer
    {
        public int ID { get; set; }
        public int GId { get; set; }
        public int PerId { get; set; }
        public bool CanView { get; set; }
        public bool CanAdd { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
    }

   
}
