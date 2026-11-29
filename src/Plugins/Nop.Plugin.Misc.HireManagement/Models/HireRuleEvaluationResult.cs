// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.Models.HireRuleEvaluationResult
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

using Nop.Plugin.Misc.HireManagement.Domain;
using System;

#nullable enable
namespace Nop.Plugin.Misc.HireManagement.Models;

public record HireRuleEvaluationResult
{
  public bool IsValid { get; init; }

  public 
  #nullable disable
  string Error { get; init; }

  public HirePaymentRequirement PaymentRequirement { get; init; }

  public Decimal DepositAmount { get; init; }

  public static HireRuleEvaluationResult Invalid(string error)
  {
    return new HireRuleEvaluationResult()
    {
      IsValid = false,
      Error = error
    };
  }

  public static HireRuleEvaluationResult Valid(
    HirePaymentRequirement paymentRequirement,
    Decimal depositAmount)
  {
    return new HireRuleEvaluationResult()
    {
      IsValid = true,
      PaymentRequirement = paymentRequirement,
      DepositAmount = depositAmount
    };
  }

  public HireRuleEvaluationResult()
  {
  }
}
