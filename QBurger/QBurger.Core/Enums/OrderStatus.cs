namespace QBurger.Core.Enums
{
    public enum OrderStatus
    {
        Pending = 0,
        Confirmed = 1,
        Preparing = 2,
        OutForDelivery = 3,
        ReadyForPickup = 4,
        Completed = 5,
        Cancelled = 6
    }
}