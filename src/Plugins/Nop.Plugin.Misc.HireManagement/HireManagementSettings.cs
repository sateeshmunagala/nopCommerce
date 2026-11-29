// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.HireManagementSettings
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

using Nop.Core.Configuration;

#nullable disable
namespace Nop.Plugin.Misc.HireManagement;

public class HireManagementSettings : ISettings
{
  public int BufferHoursBefore { get; set; }

  public int BufferHoursAfter { get; set; }

  public string MondayOpen { get; set; } = "00:00";

  public string MondayClose { get; set; } = "23:59";

  public string TuesdayOpen { get; set; } = "00:00";

  public string TuesdayClose { get; set; } = "23:59";

  public string WednesdayOpen { get; set; } = "00:00";

  public string WednesdayClose { get; set; } = "23:59";

  public string ThursdayOpen { get; set; } = "00:00";

  public string ThursdayClose { get; set; } = "23:59";

  public string FridayOpen { get; set; } = "00:00";

  public string FridayClose { get; set; } = "23:59";

  public string SaturdayOpen { get; set; } = "00:00";

  public string SaturdayClose { get; set; } = "23:59";

  public string SundayOpen { get; set; } = "00:00";

  public string SundayClose { get; set; } = "23:59";
}
