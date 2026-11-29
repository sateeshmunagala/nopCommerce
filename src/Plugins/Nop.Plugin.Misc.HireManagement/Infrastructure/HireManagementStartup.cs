// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.Infrastructure.HireManagementStartup
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Domain.Orders;
using Nop.Core.Events;
using Nop.Core.Infrastructure;
using Nop.Plugin.Misc.HireManagement.Services;
using Nop.Services.Catalog;
using Nop.Services.Events;
using Nop.Services.Orders;

#nullable disable
namespace Nop.Plugin.Misc.HireManagement.Infrastructure;

public class HireManagementStartup : INopStartup
{
  public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
  {
    services.AddScoped<IHireRulesService, HireRulesService>();
    services.AddScoped<IHireBookingService, HireBookingService>();
    services.AddScoped<IHireOrderSyncService, HireOrderSyncService>();
    services.AddScoped<IProductAttributeParser, HireProductAttributeParser>();
    services.AddScoped<IShoppingCartService, HireShoppingCartService>();
    services.AddScoped<IConsumer<OrderPlacedEvent>, HireOrderEventConsumer>();
    services.AddScoped<IConsumer<OrderStatusChangedEvent>, HireOrderEventConsumer>();
    services.AddScoped<IConsumer<EntityDeletedEvent<Nop.Core.Domain.Orders.Order>>, HireOrderEventConsumer>();
  }

  public void Configure(IApplicationBuilder application)
  {
  }

  public int Order => 3000;
}
