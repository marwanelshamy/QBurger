using QBurger.Core.Models;

namespace QBurger.Core.Interfaces
{
    public interface IInvoiceService
    {
        // Returns raw PDF bytes for a single order's invoice/receipt.
        byte[] GenerateOrderInvoice(Order order, string branchName);
    }
}