// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.Models.Admin.HireBookingRowModel
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

using Nop.Plugin.Misc.HireManagement.Domain;
using System;

#nullable enable
namespace Nop.Plugin.Misc.HireManagement.Models.Admin;

public record HireBookingRowModel
{
  public int Id { get; init; }

  public HireAvailabilityState Status { get; init; }

  public DateTime StartUtc { get; init; }

  public DateTime EndUtc { get; init; }

  public int? CustomerId { get; init; }

  public 
  #nullable disable
  string CustomerEmail { get; init; }

  public int? OrderId { get; init; }

  public int? OrderItemId { get; init; }

  public Decimal PaidAmount { get; init; }

  public int Quantity { get; init; }

  public string AdminNote { get; init; }

  public bool IsSurchargeReviewRequired { get; init; }

  public HireBookingRowModel()
  {
  }
}
