using QBurger.Core.DTOs;
using QBurger.Core.Enums;
using QBurger.Core.Interfaces;
using QBurger.Core.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace QBurger.Infrastructure.Services
{
    public class OrderService : IOrderService
    {
        private const decimal DeliveryFee = 30.00m;
        private const decimal PointsRate = 0.1m;

        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OrderResultDto> PlaceOrderAsync(CreateOrderDto dto)
        {
            if (dto.Cart.Items.Count == 0)
                throw new InvalidOperationException("Cannot place an order with an empty cart.");

            // 1. Validate promo code (if any) using live data, never trust client-side discount math
            PromoCode? promoCode = null;
            decimal discountAmount = 0;

            if (!string.IsNullOrWhiteSpace(dto.PromoCode))
            {
                promoCode = await _unitOfWork.PromoCodes.FirstOrDefaultAsync(p => p.Code == dto.PromoCode);
                if (promoCode != null && promoCode.IsCurrentlyValid)
                {
                    var subtotal = dto.Cart.Subtotal;
                    if (promoCode.MinOrderAmount == null || subtotal >= promoCode.MinOrderAmount)
                    {
                        discountAmount = promoCode.IsPercentage
                            ? subtotal * (promoCode.Value / 100m)
                            : promoCode.Value;

                        if (promoCode.MaxDiscountAmount.HasValue)
                            discountAmount = Math.Min(discountAmount, promoCode.MaxDiscountAmount.Value);
                    }
                    else
                    {
                        promoCode = null; // didn't meet minimum, ignore silently
                    }
                }
                else
                {
                    promoCode = null; // expired/invalid, ignore silently
                }
            }

            // 2. Calculate totals server-side
            var subtotalAmount = dto.Cart.Subtotal;

            // A fixed-amount promo bigger than the cart must not produce a negative
            // discount/total (which would otherwise read as money owed to the customer).
            discountAmount = Math.Clamp(discountAmount, 0m, subtotalAmount);

            var deliveryFee = dto.FulfillmentType == FulfillmentType.Delivery ? DeliveryFee : 0;
            var total = subtotalAmount - discountAmount + deliveryFee;
            var pointsEarned = (int)(total * PointsRate);

            // 2b. A delivery address may only ever be attached to an order by the user
            // who owns it. Without this check a client could post any address id and
            // have someone else's address printed on the kitchen ticket.
            var deliveryAddressId = await ResolveDeliveryAddressIdAsync(dto);

            // 2c. The branch comes from a client-controlled hidden field, so confirm it
            // exists and is active before taking the order (an unknown id would
            // otherwise fail on the FK with an unhandled 500).
            var branch = await _unitOfWork.Branches.FirstOrDefaultAsync(
                b => b.Id == dto.BranchId && b.IsActive);
            if (branch == null)
                throw new InvalidOperationException("The selected branch is not available.");

            // 3. Build the Order graph in memory (nothing hits the DB yet)
            var order = new Order
            {
                OrderNumber = await GenerateUniqueOrderNumberAsync(),
                ApplicationUserId = dto.ApplicationUserId,
                GuestName = dto.GuestName,
                GuestPhone = dto.GuestPhone,
                BranchId = dto.BranchId,
                FulfillmentType = dto.FulfillmentType,
                DeliveryAddressId = deliveryAddressId,
                DeliveryFee = deliveryFee,
                PaymentMethod = dto.PaymentMethod,
                PaymentStatus = PaymentStatus.Pending, // online payment status gets updated by PaymentService later
                PromoCodeId = promoCode?.Id,
                Subtotal = subtotalAmount,
                DiscountAmount = discountAmount,
                Total = total,
                Status = OrderStatus.Pending,
                SpecialInstructions = dto.SpecialInstructions,
                LoyaltyPointsEarned = pointsEarned
            };

            foreach (var item in dto.Cart.Items)
            {
                var orderItem = new OrderItem
                {
                    ProductId = item.ProductId,
                    ComboId = item.ComboId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    LineTotal = item.LineTotal,
                    SpecialInstructions = item.SpecialInstructions
                };

                foreach (var extra in item.Extras)
                {
                    orderItem.OrderItemExtras.Add(new OrderItemExtra
                    {
                        ExtraId = extra.ExtraId,
                        UnitPrice = extra.Price
                    });
                }

                order.OrderItems.Add(orderItem);
            }

            // 4. Everything below is added to the change-tracker but NOT saved yet
            await _unitOfWork.Orders.AddAsync(order);

            if (promoCode != null)
            {
                promoCode.TimesUsed++;
                _unitOfWork.PromoCodes.Update(promoCode);
            }

            // Award loyalty points only for registered users (guests have no account to credit)
            if (!string.IsNullOrEmpty(dto.ApplicationUserId))
            {
                var user = await _unitOfWork.ApplicationUsers.FirstOrDefaultAsync(u => u.Id == dto.ApplicationUserId);
                if (user != null)
                {
                    user.LoyaltyPoints += pointsEarned;
                    user.LastOrderAt = DateTime.UtcNow;
                    _unitOfWork.ApplicationUsers.Update(user);

                    await _unitOfWork.LoyaltyPoints.AddAsync(new LoyaltyPoint
                    {
                        ApplicationUserId = user.Id,
                        Order = order,           // EF resolves OrderId automatically once Order is saved
                        Points = pointsEarned,
                        Reason = $"Earned from order {order.OrderNumber}"
                    });
                }
            }

            // 5. ONE SaveChangesAsync commits Order + OrderItems + OrderItemExtras +
            //    PromoCode usage count + loyalty points together, in a single transaction
            try
            {
                await _unitOfWork.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Another checkout claimed the promo code's last use between our read and
                // this write (see [ConcurrencyCheck] on PromoCode.TimesUsed). Nothing was
                // committed, so fail the attempt rather than over-redeem the code.
                throw new InvalidOperationException(
                    "That promo code was just used up. Please remove it and try again.");
            }

            return new OrderResultDto
            {
                OrderId = order.Id,
                OrderNumber = order.OrderNumber,
                Total = order.Total,
                Status = order.Status
            };
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus newStatus, string adminUserId)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order == null)
                return false;

            order.Status = newStatus;

            if (newStatus == OrderStatus.Confirmed)
                order.ConfirmedAt = DateTime.UtcNow;
            else if (newStatus == OrderStatus.Completed)
                order.CompletedAt = DateTime.UtcNow;

            _unitOfWork.Orders.Update(order);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private async Task<int?> ResolveDeliveryAddressIdAsync(CreateOrderDto dto)
        {
            // Pickup orders have no delivery address at all.
            if (dto.FulfillmentType != FulfillmentType.Delivery || dto.DeliveryAddressId == null)
                return null;

            // Guests have no saved addresses, so any id they send belongs to someone else.
            if (string.IsNullOrEmpty(dto.ApplicationUserId))
                return null;

            var address = await _unitOfWork.Addresses.FirstOrDefaultAsync(
                a => a.Id == dto.DeliveryAddressId.Value
                     && a.ApplicationUserId == dto.ApplicationUserId);

            return address?.Id;
        }

        private async Task<string> GenerateUniqueOrderNumberAsync()
        {
            // Order numbers are the only credential needed to open /Checkout/Track,
            // so they must be unguessable rather than a 4-digit Random value, and
            // unique because OrderNumber carries a unique index.
            for (var attempt = 0; attempt < 5; attempt++)
            {
                var candidate = $"QB-{DateTime.UtcNow:yyyyMMdd}-{RandomSuffix()}";

                var taken = await _unitOfWork.Orders.FirstOrDefaultAsync(o => o.OrderNumber == candidate);
                if (taken == null)
                    return candidate;
            }

            throw new InvalidOperationException("Could not allocate a unique order number.");
        }

        private static string RandomSuffix()
        {
            // Crockford-style alphabet (no I/L/O/U) so numbers stay readable over the
            // phone. 8 chars from a 32-symbol set is ~40 bits — not enumerable.
            const string alphabet = "0123456789ABCDEFGHJKMNPQRSTVWXYZ";

            var bytes = RandomNumberGenerator.GetBytes(8);
            return string.Concat(bytes.Select(b => alphabet[b % alphabet.Length]));
        }
    }
}