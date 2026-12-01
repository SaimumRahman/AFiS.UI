namespace JM.UI.Entities.Model.Navigation
{
    public class MenuItemDTO
    {
        public int RouteId { get; set; }
        public string? RouteKey { get; set; }
        public string Name { get; set; } = "";
        public string? Path { get; set; }
        public string? Icon { get; set; }
        public int SortOrder { get; set; }
        public bool IsNew { get; set; }
        public bool IsUpdated { get; set; }
        public bool IsPro { get; set; }
        public string[]? Tags { get; set; }
        public List<MenuItemDTO> Children { get; set; } = new();
    }
}