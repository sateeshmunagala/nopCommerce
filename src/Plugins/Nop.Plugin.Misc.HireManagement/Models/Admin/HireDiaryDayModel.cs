// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.Models.Admin.HireDiaryDayModel
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

using Nop.Plugin.Misc.HireManagement.Domain;
using System;

#nullable enable
namespace Nop.Plugin.Misc.HireManagement.Models.Admin;

public record HireDiaryDayModel
{
  public DateTime Date { get; init; }

  public HireAvailabilityState State { get; init; }

  public int TotalQuantity { get; init; }

  public int AffectedQuantity { get; init; }

  public int RemainingQuantity { get; init; }

  public HireDiaryDayModel()
  {
  }
}
