namespace QBurger.Core.Enums
{
    public enum PaymentMethod
    {
        CashOnDelivery = 0,
        Card = 1,
        MobileWallet = 2
    }

    public enum PaymentStatus
    {
        Pending = 0,
        Paid = 1,
        Failed = 2,
        Refunded = 3
    }
}