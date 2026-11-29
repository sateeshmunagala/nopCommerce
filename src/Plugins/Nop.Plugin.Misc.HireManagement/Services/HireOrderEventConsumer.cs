// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.Services.HireOrderEventConsumer
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

using Nop.Core.Domain.Orders;
using Nop.Core.Events;
using Nop.Services.Events;
using System.Threading.Tasks;

#nullable enable
namespace Nop.Plugin.Misc.HireManagement.Services;

public class HireOrderEventConsumer : 
  IConsumer<
  #nullable disable
  OrderPlacedEvent>,
  IConsumer<OrderStatusChangedEvent>,
  IConsumer<EntityDeletedEvent<Order>>
{
  private readonly IHireOrderSyncService _hireOrderSyncService;

  public HireOrderEventConsumer(IHireOrderSyncService hireOrderSyncService)
  {
    this._hireOrderSyncService = hireOrderSyncService;
  }

  public async Task HandleEventAsync(OrderPlacedEvent eventMessage)
  {
    Order order = eventMessage?.Order;
    if (order == null)
      return;
    int num = await this._hireOrderSyncService.SyncOrderAsync(order);
  }

  public async Task HandleEventAsync(OrderStatusChangedEvent eventMessage)
  {
    Order order = eventMessage?.Order;
    if (order == null)
      return;
    if (order.OrderStatus == OrderStatus.Cancelled)
    {
      int num1 = await this._hireOrderSyncService.ReleaseOrderAsync(order, "Order status changed to cancelled.");
    }
    else
    {
      int num2 = await this._hireOrderSyncService.SyncOrderAsync(order);
    }
  }

  public async Task HandleEventAsync(EntityDeletedEvent<Order> eventMessage)
  {
    Order entity = eventMessage?.Entity;
    if (entity == null)
      return;
    int num = await this._hireOrderSyncService.ReleaseOrderAsync(entity, "Order deleted.");
  }
}
