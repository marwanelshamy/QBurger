namespace QBurger.ViewModels.Admin
{
    public class ManageProductExtrasViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public List<ExtraCheckboxItem> AllExtras { get; set; } = new();
    }

    public class ExtraCheckboxItem
    {
        public int ExtraId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsLinked { get; set; }
    }
}