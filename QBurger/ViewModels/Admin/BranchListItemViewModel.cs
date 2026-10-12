namespace QBurger.ViewModels.Admin
{
    public class BranchListItemViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public bool IsActive { get; set; }
        public bool AcceptsDelivery { get; set; }
        public bool AcceptsPickup { get; set; }
    }
}