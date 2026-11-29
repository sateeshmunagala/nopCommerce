// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.Services.IHireBookingService
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

using Nop.Plugin.Misc.HireManagement.Domain;
using Nop.Plugin.Misc.HireManagement.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

#nullable disable
namespace Nop.Plugin.Misc.HireManagement.Services;

public interface IHireBookingService
{
  Task<HireBookingRecord> GetByIdAsync(int id);

  Task<IList<HireBookingRecord>> GetByProductAndMonthAsync(int productId, int year, int month);

  Task<IList<HireAvailabilityDay>> GetMonthlyAvailabilityAsync(int productId, int year, int month);

  Task<IList<HireAvailabilityDay>> GetMonthlyAvailabilityForDurationAsync(
    int productId,
    int year,
    int month,
    int durationDays);

  Task<(bool IsValid, string Error)> ValidateAsync(
    HireBookingRecord bookingRecord,
    int? existingRecordId = null,
    bool includeConflictCheck = true);

  Task<string> GetConflictWarningAsync(HireBookingRecord bookingRecord, int? existingRecordId = null);

  Task<bool> IsSelectionAvailableAsync(
    int productId,
    DateTime startUtc,
    DateTime endUtc,
    int requestedQuantity = 1);

  bool RequiresSurchargeReview(DateTime startStoreTime, DateTime endStoreTime);

  Task InsertAsync(HireBookingRecord bookingRecord);

  Task UpdateAsync(HireBookingRecord bookingRecord);

  Task DeleteAsync(HireBookingRecord bookingRecord);

  Task<(bool Saved, string Error)> SaveValidatedAsync(
    HireBookingRecord bookingRecord,
    int? existingRecordId = null,
    bool includeConflictCheck = true);
}
