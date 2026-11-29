// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.Data.Migrations.CartConflictLocalizationMigration
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

using FluentMigrator;
using Nop.Data;
using Nop.Data.Migrations;
using Nop.Web.Framework.Extensions;
using System.Collections.Generic;

#nullable disable
namespace Nop.Plugin.Misc.HireManagement.Data.Migrations;

[NopMigration("2026-01-01 00:04:00", "HireManagement cart conflict localization")]
public class CartConflictLocalizationMigration : MigrationBase
{
  public override void Up()
  {
    if (!DataSettingsManager.IsDatabaseInstalled())
      return;
    MigrationExtensions.AddOrUpdateLocaleResource((IMigration) this, new Dictionary<string, string>()
    {
      ["Plugins.Misc.HireManagement.Front.Messages.CartConflict"] = "One or more rental items in your cart are no longer available for the selected dates. Please review your rental dates."
    });
  }

  public override void Down()
  {
  }
}
