// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.Models.HireRequest
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

using System;

#nullable enable
namespace Nop.Plugin.Misc.HireManagement.Models;

public record HireRequest
{
  public int ProductId { get; init; }

  public DateTime StartUtc { get; init; }

  public DateTime EndUtc { get; init; }

  public Decimal OneDayHirePrice { get; init; }

  public HireRequest()
  {
  }
}
