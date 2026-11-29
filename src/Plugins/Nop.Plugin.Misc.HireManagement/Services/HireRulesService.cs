// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.Services.HireRulesService
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

using Nop.Plugin.Misc.HireManagement.Domain;
using Nop.Plugin.Misc.HireManagement.Models;
using System;

#nullable disable
namespace Nop.Plugin.Misc.HireManagement.Services;

public class HireRulesService : IHireRulesService
{
  private const int FullPaymentThresholdDays = 28;
  private readonly HireManagementSettings _hireManagementSettings;

  public HireRulesService(HireManagementSettings hireManagementSettings)
  {
    this._hireManagementSettings = hireManagementSettings;
  }

  public HireRuleEvaluationResult Evaluate(HireRequest request, DateTime nowUtc)
  {
    if (request.StartUtc <= nowUtc)
      return HireRuleEvaluationResult.Invalid("Start date and time must be in the future.");
    if (request.EndUtc <= request.StartUtc)
      return HireRuleEvaluationResult.Invalid("End date and time must be later than start date and time.");
    int num = (request.StartUtc - nowUtc).TotalDays > 28.0 ? 2 : 1;
    return HireRuleEvaluationResult.Valid((HirePaymentRequirement) num, num == 2 ? request.OneDayHirePrice : 0M);
  }

  public (DateTime BlockFromUtc, DateTime BlockToUtc) GetOperationalBlockWindow(
    DateTime rentalStartUtc,
    DateTime rentalEndUtc)
  {
    return (rentalStartUtc.AddHours((double) -this._hireManagementSettings.BufferHoursBefore), rentalEndUtc.AddHours((double) this._hireManagementSettings.BufferHoursAfter));
  }
}
