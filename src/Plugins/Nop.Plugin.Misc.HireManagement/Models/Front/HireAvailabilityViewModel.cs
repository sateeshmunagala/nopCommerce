// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.Models.Front.HireAvailabilityViewModel
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

using Nop.Web.Framework.Models;
using System.Collections.Generic;

#nullable enable
namespace Nop.Plugin.Misc.HireManagement.Models.Front;

public record HireAvailabilityViewModel : BaseNopModel
{
  public HireAvailabilityRequestModel Request { get; init; } = new();

  public string ProductName { get; set; } = string.Empty;

  public bool ProductFound { get; set; }

  public IList<HireAvailabilityDay> Days { get; set; } = new List<HireAvailabilityDay>();

  public HireAvailabilityViewModel()
  {
  }
}
