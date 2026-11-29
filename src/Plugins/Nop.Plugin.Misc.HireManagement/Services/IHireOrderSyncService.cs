// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.Services.IHireOrderSyncService
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

using Nop.Core.Domain.Orders;
using System.Threading.Tasks;

#nullable disable
namespace Nop.Plugin.Misc.HireManagement.Services;

public interface IHireOrderSyncService
{
  Task<int> SyncOrderAsync(Order order);

  Task<int> ReleaseOrderAsync(Order order, string reason);

  Task<int> SyncProductMonthAsync(int productId, int year, int month);
}
