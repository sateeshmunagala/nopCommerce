using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Nop.Core.Domain.Orders;
using Nop.Data;
using Nop.Plugin.Misc.HireManagement.Domain;

namespace Nop.Plugin.Misc.HireManagement.Services;

public class HireOrderSyncService : IHireOrderSyncService
{
    private readonly IRepository<HireBookingRecord> _hireBookingRecordRepository;
    private readonly IRepository<OrderItem> _orderItemRepository;
    private readonly IRepository<Order> _orderRepository;
    private readonly IHireBookingService _hireBookingService;

    public HireOrderSyncService(
        IRepository<HireBookingRecord> hireBookingRecordRepository,
        IRepository<OrderItem> orderItemRepository,
        IRepository<Order> orderRepository,
        IHireBookingService hireBookingService)
    {
        _hireBookingRecordRepository = hireBookingRecordRepository;
        _orderItemRepository = orderItemRepository;
        _orderRepository = orderRepository;
        _hireBookingService = hireBookingService;
    }

    public async Task<int> SyncOrderAsync(Order order)
    {
        if (order is null)
            return 0;

        if (order.OrderStatus == Nop.Core.Domain.Orders.OrderStatus.Cancelled)
            return await ReleaseOrderAsync(order, "Order is cancelled.");

        var rentalItems = await _orderItemRepository.Table
            .Where(item => item.OrderId == order.Id &&
                item.RentalStartDateUtc.HasValue &&
                item.RentalEndDateUtc.HasValue)
            .ToListAsync();

        var activeRentalItemIds = rentalItems.Select(item => item.Id).ToHashSet();
        await ReleaseMissingOrderItemsAsync(
            order,
            activeRentalItemIds,
            "Order item removed or rental dates changed.");

        if (rentalItems.Count == 0)
            return 0;

        var createdOrUpdated = 0;
        foreach (var item in rentalItems)
            createdOrUpdated += await SyncOrderItemAsync(order, item);

        return createdOrUpdated;
    }

    public async Task<int> SyncProductMonthAsync(int productId, int year, int month)
    {
        if (productId <= 0)
            return 0;

        var monthStartUtc = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var monthEndUtc = monthStartUtc.AddMonths(1).AddTicks(-1);
        var rentalItems = await _orderItemRepository.Table
            .Where(item => item.ProductId == productId &&
                item.RentalStartDateUtc.HasValue &&
                item.RentalEndDateUtc.HasValue &&
                item.RentalStartDateUtc.Value <= monthEndUtc &&
                item.RentalEndDateUtc.Value >= monthStartUtc)
            .ToListAsync();

        if (rentalItems.Count == 0)
            return 0;

        var orderIds = rentalItems.Select(item => item.OrderId).Distinct().ToList();
        var orders = await _orderRepository.Table
            .Where(order => orderIds.Contains(order.Id))
            .ToDictionaryAsync(order => order.Id);

        var createdOrUpdated = 0;
        foreach (var item in rentalItems)
        {
            if (!orders.TryGetValue(item.OrderId, out var order))
                continue;

            if (order.OrderStatus == Nop.Core.Domain.Orders.OrderStatus.Cancelled)
            {
                await ReleaseOrderAsync(order, "Order is cancelled.");
                continue;
            }

            createdOrUpdated += await SyncOrderItemAsync(order, item);
        }

        return createdOrUpdated;
    }

    public async Task<int> ReleaseOrderAsync(Order order, string reason)
    {
        if (order is null)
            return 0;

        var records = await _hireBookingRecordRepository.Table
            .Where(record => record.OrderId == order.Id && !record.IsCancelled)
            .ToListAsync();

        if (records.Count == 0)
            return 0;

        foreach (var record in records)
        {
            record.IsCancelled = true;
            record.CancelledOnUtc = DateTime.UtcNow;
            record.CancellationNote = reason;
            record.UpdatedOnUtc = DateTime.UtcNow;
        }

        foreach (var record in records)
            await _hireBookingRecordRepository.UpdateAsync(record, true);

        return records.Count;
    }

    private async Task<int> SyncOrderItemAsync(Order order, OrderItem item)
    {
        var rentalStartUtc = item.RentalStartDateUtc!.Value;
        var rentalEndUtc = item.RentalEndDateUtc!.Value;
        var bookingRecord = await _hireBookingRecordRepository.Table
            .FirstOrDefaultAsync(record => record.OrderItemId == item.Id);

        if (bookingRecord is null)
        {
            bookingRecord = await _hireBookingRecordRepository.Table
                .FirstOrDefaultAsync(record =>
                    record.OrderId == order.Id &&
                    record.ProductId == item.ProductId &&
                    record.StatusId == 2 &&
                    record.StartUtc == rentalStartUtc &&
                    record.EndUtc == rentalEndUtc);
        }

        if (bookingRecord is not null)
        {
            var quantity = Math.Max(item.Quantity, 1);
            if (!bookingRecord.IsCancelled &&
                bookingRecord.Quantity == quantity &&
                bookingRecord.OrderItemId == item.Id &&
                bookingRecord.StartUtc == rentalStartUtc &&
                bookingRecord.EndUtc == rentalEndUtc &&
                bookingRecord.CustomerId == order.CustomerId &&
                bookingRecord.OrderId == order.Id &&
                bookingRecord.PaidAmount == item.PriceInclTax)
            {
                return 0;
            }

            bookingRecord.IsCancelled = false;
            bookingRecord.CancelledOnUtc = null;
            bookingRecord.CancellationNote = null;
            bookingRecord.StartUtc = rentalStartUtc;
            bookingRecord.EndUtc = rentalEndUtc;
            bookingRecord.CustomerId = order.CustomerId;
            bookingRecord.OrderId = order.Id;
            bookingRecord.Quantity = quantity;
            bookingRecord.OrderItemId = item.Id;
            bookingRecord.PaidAmount = item.PriceInclTax;
            bookingRecord.UpdatedOnUtc = DateTime.UtcNow;

            var (saved, _) = await _hireBookingService.SaveValidatedAsync(bookingRecord, bookingRecord.Id);
            return saved ? 1 : 0;
        }

        var now = DateTime.UtcNow;
        var newBookingRecord = new HireBookingRecord
        {
            ProductId = item.ProductId,
            StatusId = 2,
            StartUtc = rentalStartUtc,
            EndUtc = rentalEndUtc,
            CustomerId = order.CustomerId,
            OrderId = order.Id,
            OrderItemId = item.Id,
            PaidAmount = item.PriceInclTax,
            Quantity = Math.Max(item.Quantity, 1),
            AdminNote = "Created from website order",
            IsCancelled = false,
            CancellationNote = string.Empty,
            CreatedOnUtc = now,
            UpdatedOnUtc = now
        };

        var (created, _) = await _hireBookingService.SaveValidatedAsync(newBookingRecord);
        return created ? 1 : 0;
    }

    private async Task<int> ReleaseMissingOrderItemsAsync(
        Order order,
        HashSet<int> activeRentalItemIds,
        string reason)
    {
        var records = await _hireBookingRecordRepository.Table
            .Where(record => record.OrderId == order.Id && record.StatusId == 2 && !record.IsCancelled)
            .ToListAsync();

        var updated = 0;
        foreach (var record in records)
        {
            if (!record.OrderItemId.HasValue || activeRentalItemIds.Contains(record.OrderItemId.Value))
                continue;

            record.IsCancelled = true;
            record.CancelledOnUtc = DateTime.UtcNow;
            record.CancellationNote = reason;
            record.UpdatedOnUtc = DateTime.UtcNow;
            await _hireBookingRecordRepository.UpdateAsync(record, true);
            updated++;
        }

        return updated;
    }
}
