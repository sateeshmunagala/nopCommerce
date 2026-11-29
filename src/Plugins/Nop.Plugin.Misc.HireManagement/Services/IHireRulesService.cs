// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.Services.IHireRulesService
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

using Nop.Plugin.Misc.HireManagement.Models;
using System;

#nullable disable
namespace Nop.Plugin.Misc.HireManagement.Services;

public interface IHireRulesService
{
  HireRuleEvaluationResult Evaluate(HireRequest request, DateTime nowUtc);

  (DateTime BlockFromUtc, DateTime BlockToUtc) GetOperationalBlockWindow(
    DateTime rentalStartUtc,
    DateTime rentalEndUtc);
}
