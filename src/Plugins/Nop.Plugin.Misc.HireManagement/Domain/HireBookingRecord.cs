// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.Domain.HireBookingRecord
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

using Nop.Core;
using System;

#nullable disable
namespace Nop.Plugin.Misc.HireManagement.Domain;

public class HireBookingRecord : BaseEntity
{
  public int ProductId { get; set; }

  public int StatusId { get; set; }

  public DateTime StartUtc { get; set; }

  public DateTime EndUtc { get; set; }

  public int? CustomerId { get; set; }

  public int? OrderId { get; set; }

  public int? OrderItemId { get; set; }

  public Decimal PaidAmount { get; set; }

  public int Quantity { get; set; }

  public string AdminNote { get; set; }

  public bool IsCancelled { get; set; }

  public DateTime? CancelledOnUtc { get; set; }

  public string CancellationNote { get; set; }

  public DateTime CreatedOnUtc { get; set; }

  public DateTime UpdatedOnUtc { get; set; }

  public HireAvailabilityState Status
  {
    get => (HireAvailabilityState) this.StatusId;
    set => this.StatusId = (int) value;
  }
}
