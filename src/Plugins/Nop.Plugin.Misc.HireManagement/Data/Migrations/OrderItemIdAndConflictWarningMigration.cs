// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.Data.Migrations.OrderItemIdAndConflictWarningMigration
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

using FluentMigrator;
using Nop.Data;
using Nop.Data.Mapping;
using Nop.Data.Migrations;
using Nop.Plugin.Misc.HireManagement.Domain;
using Nop.Web.Framework.Extensions;
using System.Collections.Generic;

#nullable disable
namespace Nop.Plugin.Misc.HireManagement.Data.Migrations;

[NopMigration("2026-01-01 00:03:00", "HireManagement order item and conflict warning fields")]
public class OrderItemIdAndConflictWarningMigration : MigrationBase
{
  public override void Up()
  {
    if (!DataSettingsManager.IsDatabaseInstalled())
      return;
    string tableName = NameCompatibilityManager.GetTableName(typeof (HireBookingRecord));
    if (!this.Schema.Table(tableName).Column("OrderItemId").Exists())
      this.Alter.Table(tableName).AddColumn("OrderItemId").AsInt32().Nullable();
    MigrationExtensions.AddOrUpdateLocaleResource((IMigration) this, new Dictionary<string, string>()
    {
      ["Plugins.Misc.HireManagement.Fields.OrderItemId"] = "Order item ID",
      ["Plugins.Misc.HireManagement.Messages.PotentialConflictSaved"] = "Potential conflict detected with an existing booking/unavailability record. This record was saved because admin conflict blocking is disabled."
    });
  }

  public override void Down()
  {
  }
}
