// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.Data.Migrations.BookingQuantityAndCancellationMigration
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

using FluentMigrator;
using Nop.Data;
using Nop.Data.Mapping;
using Nop.Data.Migrations;
using Nop.Plugin.Misc.HireManagement.Domain;

#nullable disable
namespace Nop.Plugin.Misc.HireManagement.Data.Migrations;

[NopMigration("2026-01-01 00:02:00", "HireManagement booking quantity and cancellation fields")]
public class BookingQuantityAndCancellationMigration : MigrationBase
{
  public override void Up()
  {
    if (!DataSettingsManager.IsDatabaseInstalled())
      return;
    string tableName = NameCompatibilityManager.GetTableName(typeof (HireBookingRecord));
    if (!this.Schema.Table(tableName).Column("Quantity").Exists())
      this.Alter.Table(tableName).AddColumn("Quantity").AsInt32().NotNullable().SetExistingRowsTo((object) 1);
    if (!this.Schema.Table(tableName).Column("IsCancelled").Exists())
      this.Alter.Table(tableName).AddColumn("IsCancelled").AsBoolean().NotNullable().SetExistingRowsTo((object) false);
    if (!this.Schema.Table(tableName).Column("CancelledOnUtc").Exists())
      this.Alter.Table(tableName).AddColumn("CancelledOnUtc").AsDateTime2().Nullable();
    if (this.Schema.Table(tableName).Column("CancellationNote").Exists())
      return;
    this.Alter.Table(tableName).AddColumn("CancellationNote").AsString().Nullable();
  }

  public override void Down()
  {
  }
}
