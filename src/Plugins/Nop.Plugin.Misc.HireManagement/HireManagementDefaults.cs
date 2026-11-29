// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.HireManagementDefaults
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

#nullable disable
namespace Nop.Plugin.Misc.HireManagement;

public class HireManagementDefaults
{
  public static string SystemName => "Misc.HireManagement";

  public static string ConfigurationRouteName => "Plugin.Misc.HireManagement.Configure";

  public static string PublicAvailabilityRouteName
  {
    get => "Plugin.Misc.HireManagement.Public.Availability";
  }

  public static string PublicValidateRentalSelectionRouteName
  {
    get => "Plugin.Misc.HireManagement.Public.ValidateRentalSelection";
  }

  public static string PublicMonthlyAvailabilityRouteName
  {
    get => "Plugin.Misc.HireManagement.Public.MonthlyAvailability";
  }
}
