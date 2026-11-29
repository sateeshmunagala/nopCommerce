// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.Data.Mapping.Builders.HireBookingRecordBuilder
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

using FluentMigrator.Builders.Create.Table;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Data.Extensions;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.Misc.HireManagement.Domain;
using System.Data;

#nullable disable
namespace Nop.Plugin.Misc.HireManagement.Data.Mapping.Builders;

public class HireBookingRecordBuilder : NopEntityBuilder<HireBookingRecord>
{
  public override void MapEntity(CreateTableExpressionBuilder table)
  {
    FluentMigratorExtensions.ForeignKey<Product>(table.WithColumn("ProductId").AsInt32(), (string) null, (string) null, Rule.Cascade);
    FluentMigratorExtensions.ForeignKey<Customer>(table.WithColumn("CustomerId").AsInt32().Nullable(), (string) null, (string) null, Rule.Cascade);
    FluentMigratorExtensions.ForeignKey<Order>(table.WithColumn("OrderId").AsInt32().Nullable(), (string) null, (string) null, Rule.Cascade);
    FluentMigratorExtensions.ForeignKey<OrderItem>(table.WithColumn("OrderItemId").AsInt32().Nullable(), (string) null, (string) null, Rule.Cascade);
  }
}
