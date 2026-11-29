// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.Data.Migrations.SchemaMigration
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

using FluentMigrator;
using Nop.Data.Extensions;
using Nop.Data.Migrations;
using Nop.Plugin.Misc.HireManagement.Domain;

#nullable disable
namespace Nop.Plugin.Misc.HireManagement.Data.Migrations;

[NopMigration("2026-01-01 00:00:00", "HireManagement base schema")]
public class SchemaMigration : Migration
{
  public override void Up()
  {
    FluentMigratorExtensions.CreateTableIfNotExists<HireBookingRecord>((MigrationBase) this);
  }

  public override void Down()
  {
    FluentMigratorExtensions.DeleteTableIfExists<HireBookingRecord>((Migration) this);
  }
}
