// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.Infrastructure.RouteProvider
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routing;

#nullable disable
namespace Nop.Plugin.Misc.HireManagement.Infrastructure;

public class RouteProvider : IRouteProvider
{
  public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
  {
    endpointRouteBuilder.MapControllerRoute(HireManagementDefaults.ConfigurationRouteName, "Admin/HireManagement/Configure", (object) new
    {
      controller = "HireManagement",
      action = "Configure",
      area = "Admin"
    });
    endpointRouteBuilder.MapControllerRoute(HireManagementDefaults.PublicAvailabilityRouteName, "hire/availability/{productId?}", (object) new
    {
      controller = "HirePublic",
      action = "Availability"
    });
    endpointRouteBuilder.MapControllerRoute(HireManagementDefaults.PublicValidateRentalSelectionRouteName, "hire/validate-selection", (object) new
    {
      controller = "HirePublic",
      action = "ValidateRentalSelection"
    });
    endpointRouteBuilder.MapControllerRoute(HireManagementDefaults.PublicMonthlyAvailabilityRouteName, "hire/monthly-availability", (object) new
    {
      controller = "HirePublic",
      action = "MonthlyAvailability"
    });
  }

  public int Priority => 0;
}
