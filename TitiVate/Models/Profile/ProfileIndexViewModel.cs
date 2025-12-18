namespace TitiVat.Models
{
    public class ProfileIndexViewModel
    {
        public List<Profile>? Profiles { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }

        public string? SearchTerm { get; set; }
        public bool ShowActiveOnly { get; set; } = true;
        public DynamicTableModel? DynamicTableData { get; set; }
        public Profile? SelectedProfile { get; set; }

    }
}
