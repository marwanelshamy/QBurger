using QBurger.Core.Interfaces;
using QBurger.Core.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QBurger.Infrastructure.Services
{
    public class InvoiceService : IInvoiceService
    {
        public byte[] GenerateOrderInvoice(Order order, string branchName)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A5);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("Q Burger").FontSize(20).Bold();
                        col.Item().Text(branchName).FontSize(11).FontColor(Colors.Grey.Darken1);
                        col.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                    });

                    page.Content().PaddingVertical(15).Column(col =>
                    {
                        col.Spacing(8);

                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Text(t =>
                            {
                                t.Span("Order #: ").SemiBold();
                                t.Span(order.OrderNumber);
                            });
                            row.RelativeItem().AlignRight().Text(t =>
                            {
                                t.Span("Date: ").SemiBold();
                                t.Span(order.CreatedAt.ToLocalTime().ToString("dd MMM yyyy, HH:mm"));
                            });
                        });

                        var customerName = !string.IsNullOrEmpty(order.GuestName)
                            ? order.GuestName
                            : (order.ApplicationUser?.FullName ?? "—");
                        var customerPhone = !string.IsNullOrEmpty(order.GuestPhone)
                            ? order.GuestPhone
                            : order.ApplicationUser?.PhoneNumber;

                        col.Item().Text(t =>
                        {
                            t.Span("Customer: ").SemiBold();
                            t.Span($"{customerName} ({customerPhone ?? "—"})");
                        });

                        col.Item().Text(t =>
                        {
                            t.Span("Type: ").SemiBold();
                            t.Span(order.FulfillmentType.ToString());
                        });

                        col.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                        // Items table
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(4);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(2);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Text("Item").Bold();
                                header.Cell().AlignCenter().Text("Qty").Bold();
                                header.Cell().AlignRight().Text("Total").Bold();
                                header.Cell().ColumnSpan(3).PaddingTop(2).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                            });

                            foreach (var item in order.OrderItems)
                            {
                                var itemName = item.Product?.Name ?? item.Combo?.Name ?? "—";
                                table.Cell().Text(itemName);
                                table.Cell().AlignCenter().Text(item.Quantity.ToString());
                                table.Cell().AlignRight().Text($"EGP {item.LineTotal:0.00}");

                                if (item.OrderItemExtras.Any())
                                {
                                    var extrasText = string.Join(", ", item.OrderItemExtras.Select(e => e.Extra?.Name ?? "—"));
                                    table.Cell().ColumnSpan(3).PaddingLeft(5).Text($"+ {extrasText}").FontSize(8).FontColor(Colors.Grey.Darken1);
                                }
                            }
                        });

                        col.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                        // Totals
                        col.Item().AlignRight().Column(totals =>
                        {
                            totals.Item().Text($"Subtotal: EGP {order.Subtotal:0.00}");
                            if (order.DiscountAmount > 0)
                                totals.Item().Text($"Discount: -EGP {order.DiscountAmount:0.00}").FontColor(Colors.Green.Darken1);
                            if (order.DeliveryFee > 0)
                                totals.Item().Text($"Delivery: EGP {order.DeliveryFee:0.00}");
                            totals.Item().PaddingTop(3).Text($"Total: EGP {order.Total:0.00}").Bold().FontSize(13);
                        });

                        if (!string.IsNullOrEmpty(order.SpecialInstructions))
                        {
                            col.Item().PaddingTop(10).Text(t =>
                            {
                                t.Span("Note: ").SemiBold();
                                t.Span(order.SpecialInstructions);
                            });
                        }
                    });

                    page.Footer().AlignCenter().Text("Thank you for ordering from Q Burger!")
                        .FontSize(9).FontColor(Colors.Grey.Darken1);
                });
            });

            return document.GeneratePdf();
        }
    }
}