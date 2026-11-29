// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.Services.HireBookingService
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

using Nop.Core;
using Nop.Core.Caching;
using Nop.Core.Domain.Catalog;
using Nop.Data;
using Nop.Plugin.Misc.HireManagement.Domain;
using Nop.Plugin.Misc.HireManagement.Models;
using Nop.Services.Catalog;
using Nop.Services.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Transactions;

#nullable enable
namespace Nop.Plugin.Misc.HireManagement.Services;

public class HireBookingService : IHireBookingService
{
  private readonly 
  #nullable disable
  IRepository<HireBookingRecord> _hireBookingRecordRepository;
  private readonly IProductService _productService;
  private readonly IDateTimeHelper _dateTimeHelper;
  private readonly HireManagementSettings _hireManagementSettings;

  public HireBookingService(
    IRepository<HireBookingRecord> hireBookingRecordRepository,
    IProductService productService,
    IDateTimeHelper dateTimeHelper,
    HireManagementSettings hireManagementSettings)
  {
    this._hireBookingRecordRepository = hireBookingRecordRepository;
    this._productService = productService;
    this._dateTimeHelper = dateTimeHelper;
    this._hireManagementSettings = hireManagementSettings;
  }

  public async Task<HireBookingRecord> GetByIdAsync(int id)
  {
    return await this._hireBookingRecordRepository.GetByIdAsync(new int?(id), (Func<ICacheKeyService, CacheKey>) null, true, false);
  }

  public async Task<IList<HireBookingRecord>> GetByProductAndMonthAsync(
    int productId,
    int year,
    int month)
  {
    DateTime fromUtc = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
    DateTime toUtc = fromUtc.AddMonths(1).AddTicks(-1L);
    return (IList<HireBookingRecord>) await AsyncIQueryableExtensions.ToListAsync<HireBookingRecord>((IQueryable<HireBookingRecord>) this._hireBookingRecordRepository.Table.Where<HireBookingRecord>((Expression<Func<HireBookingRecord, bool>>) (record => record.ProductId == productId && record.StartUtc <= toUtc && record.EndUtc >= fromUtc && !record.IsCancelled)).OrderBy<HireBookingRecord, DateTime>((Expression<Func<HireBookingRecord, DateTime>>) (record => record.StartUtc)));
  }

  public async Task<IList<HireAvailabilityDay>> GetMonthlyAvailabilityAsync(
    int productId,
    int year,
    int month)
  {
    Product productByIdAsync = await this._productService.GetProductByIdAsync(productId);
    if (productByIdAsync == null || productByIdAsync.Deleted || !productByIdAsync.Published)
      return (IList<HireAvailabilityDay>) new List<HireAvailabilityDay>();
    int totalStock = HireBookingService.GetEffectiveFleetQuantity(productByIdAsync);
    int lowAvailabilityThreshold = Math.Max(productByIdAsync.MinStockQuantity, 0);
    int daysInMonth = DateTime.DaysInMonth(year, month);
    List<HireAvailabilityDay> availability = new List<HireAvailabilityDay>(daysInMonth);
    DateTime monthStartUtc = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
    DateTime dateTime = monthStartUtc.AddMonths(1);
    DateTime monthEndUtc = dateTime.AddTicks(-1L);
    List<HireBookingRecord> listAsync = await AsyncIQueryableExtensions.ToListAsync<HireBookingRecord>(this._hireBookingRecordRepository.Table.Where<HireBookingRecord>((Expression<Func<HireBookingRecord, bool>>) (record => record.ProductId == productId && !record.IsCancelled && record.StartUtc <= monthEndUtc && record.EndUtc >= monthStartUtc)));
    for (int day = 1; day <= daysInMonth; ++day)
    {
      DateTime windowStartUtc = new DateTime(year, month, day, 0, 0, 0, DateTimeKind.Utc);
      dateTime = windowStartUtc.AddDays(1.0);
      DateTime windowEndUtc = dateTime.AddTicks(-1L);
      HireAvailabilityState stateForWindow = this.EvaluateStateForWindow((IList<HireBookingRecord>) listAsync, windowStartUtc, windowEndUtc, totalStock, lowAvailabilityThreshold);
      int num1 = Math.Min(Math.Max(this.CalculateUnavailableQuantityForWindow((IList<HireBookingRecord>) listAsync, windowStartUtc, windowEndUtc, totalStock) + this.CalculateBookedQuantityForWindow((IList<HireBookingRecord>) listAsync, windowStartUtc, windowEndUtc), 0), Math.Max(totalStock, 0));
      int num2 = Math.Max(Math.Max(totalStock, 0) - num1, 0);
      availability.Add(new HireAvailabilityDay()
      {
        Date = windowStartUtc.Date,
        State = stateForWindow,
        TotalQuantity = Math.Max(totalStock, 0),
        AffectedQuantity = num1,
        RemainingQuantity = num2
      });
    }
    return (IList<HireAvailabilityDay>) availability;
  }

  public async Task<IList<HireAvailabilityDay>> GetMonthlyAvailabilityForDurationAsync(
    int productId,
    int year,
    int month,
    int durationDays)
  {
    Product productByIdAsync = await this._productService.GetProductByIdAsync(productId);
    if (productByIdAsync == null || productByIdAsync.Deleted || !productByIdAsync.Published)
      return (IList<HireAvailabilityDay>) new List<HireAvailabilityDay>();
    int totalStock = HireBookingService.GetEffectiveFleetQuantity(productByIdAsync);
    int lowAvailabilityThreshold = Math.Max(productByIdAsync.MinStockQuantity, 0);
    if (durationDays < 1)
      durationDays = 1;
    DateTime dateTime1 = this._dateTimeHelper.ConvertToUserTime(DateTime.UtcNow, TimeZoneInfo.Utc, this._dateTimeHelper.DefaultStoreTimeZone);
    DateTime todayStoreDate = dateTime1.Date;
    int daysInMonth = DateTime.DaysInMonth(year, month);
    List<HireAvailabilityDay> availability = new List<HireAvailabilityDay>(daysInMonth);
    DateTime dateTime2 = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
    dateTime1 = dateTime2.AddMonths(1);
    DateTime dateTime3 = dateTime1.AddTicks(-1L);
    DateTime searchFromUtc = dateTime2.AddHours((double) (-this._hireManagementSettings.BufferHoursBefore - this._hireManagementSettings.BufferHoursAfter) - (double) durationDays * 24.0);
    DateTime searchToUtc = dateTime3.AddHours((double) (this._hireManagementSettings.BufferHoursBefore + this._hireManagementSettings.BufferHoursAfter) + (double) durationDays * 24.0);
    List<HireBookingRecord> listAsync = await AsyncIQueryableExtensions.ToListAsync<HireBookingRecord>(this._hireBookingRecordRepository.Table.Where<HireBookingRecord>((Expression<Func<HireBookingRecord, bool>>) (record => record.ProductId == productId && !record.IsCancelled && record.StartUtc <= searchToUtc && record.EndUtc >= searchFromUtc)));
    for (int day = 1; day <= daysInMonth; ++day)
    {
      DateTime startStoreDate = new DateTime(year, month, day, 0, 0, 0, DateTimeKind.Unspecified);
      if (startStoreDate.Date < todayStoreDate)
      {
        availability.Add(new HireAvailabilityDay()
        {
          Date = startStoreDate.Date,
          State = HireAvailabilityState.Unavailable
        });
      }
      else
      {
        (DateTime dateTime4, DateTime dateTime5) = this.BuildDurationWindowUtc(startStoreDate, durationDays);
        HireAvailabilityState stateForWindow = this.EvaluateStateForWindow((IList<HireBookingRecord>) listAsync, dateTime4, dateTime5, totalStock, lowAvailabilityThreshold);
        int num1 = Math.Min(Math.Max(this.CalculateUnavailableQuantityForWindow((IList<HireBookingRecord>) listAsync, dateTime4, dateTime5, totalStock) + this.CalculateBookedQuantityForWindow((IList<HireBookingRecord>) listAsync, dateTime4, dateTime5), 0), Math.Max(totalStock, 0));
        int num2 = Math.Max(Math.Max(totalStock, 0) - num1, 0);
        availability.Add(new HireAvailabilityDay()
        {
          Date = startStoreDate.Date,
          State = stateForWindow,
          TotalQuantity = Math.Max(totalStock, 0),
          AffectedQuantity = num1,
          RemainingQuantity = num2
        });
      }
    }
    return (IList<HireAvailabilityDay>) availability;
  }

  public async Task<(bool IsValid, string Error)> ValidateAsync(
    HireBookingRecord bookingRecord,
    int? existingRecordId = null,
    bool includeConflictCheck = true)
  {
    if (bookingRecord.ProductId <= 0)
      return (false, "Product is required.");
    if (bookingRecord.StartUtc >= bookingRecord.EndUtc)
      return (false, "End date and time must be later than start date and time.");
    if (bookingRecord.Status == HireAvailabilityState.Available)
      return (false, "Only FullyBooked or Unavailable records can be stored.");
    if (bookingRecord.Status == HireAvailabilityState.FullyBooked)
    {
      if (!bookingRecord.CustomerId.HasValue || bookingRecord.CustomerId.Value <= 0)
        return (false, "Customer ID is required when status is FullyBooked.");
      if (!bookingRecord.OrderId.HasValue || bookingRecord.OrderId.Value <= 0)
        return (false, "Order ID is required when status is FullyBooked.");
    }
    if (!includeConflictCheck)
      return (true, string.Empty);
    string conflictWarningAsync = await this.GetConflictWarningAsync(bookingRecord, existingRecordId);
    return string.IsNullOrEmpty(conflictWarningAsync) ? (true, string.Empty) : (false, conflictWarningAsync);
  }

  public async Task<string> GetConflictWarningAsync(
    HireBookingRecord bookingRecord,
    int? existingRecordId = null)
  {
    if (bookingRecord.ProductId <= 0 || bookingRecord.StartUtc >= bookingRecord.EndUtc)
      return string.Empty;
    var newStartUtc = GetEffectiveBlockStart(bookingRecord);
    var newEndUtc = GetEffectiveBlockEnd(bookingRecord);
    var records = await _hireBookingRecordRepository.Table
      .Where(record => record.ProductId == bookingRecord.ProductId &&
        (!existingRecordId.HasValue || record.Id != existingRecordId.Value) &&
        !record.IsCancelled &&
        (record.StatusId == 2 || record.StatusId == 3))
      .ToListAsync();
    foreach (var record in records)
    {
      if (Intersects(newStartUtc, newEndUtc, GetEffectiveBlockStart(record), GetEffectiveBlockEnd(record)))
        return "The selected dates conflict with an existing booking or unavailability period.";
    }
    return string.Empty;
  }

  public async Task<bool> IsSelectionAvailableAsync(
    int productId,
    DateTime startUtc,
    DateTime endUtc,
    int requestedQuantity = 1)
  {
    if (productId <= 0 || startUtc >= endUtc || requestedQuantity < 1)
      return false;
    Product product = await this._productService.GetProductByIdAsync(productId);
    if (product == null || product.Deleted || !product.Published)
      return false;
    DateTime requestedStart = this.GetEffectiveBlockStart(new HireBookingRecord()
    {
      StartUtc = startUtc,
      EndUtc = endUtc
    });
    DateTime requestedEnd = this.GetEffectiveBlockEnd(new HireBookingRecord()
    {
      StartUtc = startUtc,
      EndUtc = endUtc
    });
    List<HireBookingRecord> listAsync = await AsyncIQueryableExtensions.ToListAsync<HireBookingRecord>(this._hireBookingRecordRepository.Table.Where<HireBookingRecord>((Expression<Func<HireBookingRecord, bool>>) (record => record.ProductId == productId)).Where<HireBookingRecord>((Expression<Func<HireBookingRecord, bool>>) (record => !record.IsCancelled)).Where<HireBookingRecord>((Expression<Func<HireBookingRecord, bool>>) (record => record.StatusId == 2 || record.StatusId == 3)));
    int quantityForWindow = this.CalculateUnavailableQuantityForWindow((IList<HireBookingRecord>) listAsync, requestedStart, requestedEnd, product.StockQuantity);
    int num1 = listAsync.Where<HireBookingRecord>((Func<HireBookingRecord, bool>) (record => record.Status == HireAvailabilityState.FullyBooked)).Where<HireBookingRecord>((Func<HireBookingRecord, bool>) (record => HireBookingService.Intersects(requestedStart, requestedEnd, this.GetEffectiveBlockStart(record), this.GetEffectiveBlockEnd(record)))).Sum<HireBookingRecord>((Func<HireBookingRecord, int>) (record => Math.Max(record.Quantity, 1)));
    int effectiveFleetQuantity = HireBookingService.GetEffectiveFleetQuantity(product);
    int num2 = num1;
    int num3 = Math.Min(quantityForWindow + num2, effectiveFleetQuantity);
    return effectiveFleetQuantity - num3 >= requestedQuantity;
  }

  private HireAvailabilityState EvaluateStateForWindow(
    IList<HireBookingRecord> records,
    DateTime windowStartUtc,
    DateTime windowEndUtc,
    int totalStock,
    int lowAvailabilityThreshold)
  {
    int quantityForWindow = this.CalculateUnavailableQuantityForWindow(records, windowStartUtc, windowEndUtc, totalStock);
    int num1 = records.Where<HireBookingRecord>((Func<HireBookingRecord, bool>) (record => record.Status == HireAvailabilityState.FullyBooked)).Where<HireBookingRecord>((Func<HireBookingRecord, bool>) (record => HireBookingService.Intersects(windowStartUtc, windowEndUtc, this.GetEffectiveBlockStart(record), this.GetEffectiveBlockEnd(record)))).Sum<HireBookingRecord>((Func<HireBookingRecord, int>) (record => Math.Max(record.Quantity, 1)));
    int val2 = Math.Max(totalStock, 0);
    int num2 = Math.Min(quantityForWindow + num1, val2);
    int num3 = val2 - num2;
    return num3 <= 0 ? (quantityForWindow <= 0 ? HireAvailabilityState.FullyBooked : HireAvailabilityState.Unavailable) : (num3 <= lowAvailabilityThreshold ? HireAvailabilityState.LowAvailability : HireAvailabilityState.Available);
  }

  private int CalculateBookedQuantityForWindow(
    IList<HireBookingRecord> records,
    DateTime windowStartUtc,
    DateTime windowEndUtc)
  {
    return records.Where<HireBookingRecord>((Func<HireBookingRecord, bool>) (record => record.Status == HireAvailabilityState.FullyBooked)).Where<HireBookingRecord>((Func<HireBookingRecord, bool>) (record => HireBookingService.Intersects(windowStartUtc, windowEndUtc, this.GetEffectiveBlockStart(record), this.GetEffectiveBlockEnd(record)))).Sum<HireBookingRecord>((Func<HireBookingRecord, int>) (record => Math.Max(record.Quantity, 1)));
  }

  private int CalculateUnavailableQuantityForWindow(
    IList<HireBookingRecord> records,
    DateTime windowStartUtc,
    DateTime windowEndUtc,
    int totalStock)
  {
    return Math.Min(Math.Max(records.Where<HireBookingRecord>((Func<HireBookingRecord, bool>) (record => record.Status == HireAvailabilityState.Unavailable && HireBookingService.Intersects(windowStartUtc, windowEndUtc, this.GetEffectiveBlockStart(record), this.GetEffectiveBlockEnd(record)))).Sum<HireBookingRecord>((Func<HireBookingRecord, int>) (record => Math.Max(record.Quantity, 1))), 0), Math.Max(totalStock, 0));
  }

  private static int GetEffectiveFleetQuantity(Product product)
  {
    return product == null ? 1 : Math.Max(product.StockQuantity, 1);
  }

  public bool RequiresSurchargeReview(DateTime startStoreTime, DateTime endStoreTime)
  {
    return ((this.IsOutsideBusinessHours(startStoreTime) ? 1 : (this.IsOutsideBusinessHours(endStoreTime) ? 1 : 0)) | (HireBookingService.IncludesSunday(startStoreTime, endStoreTime) ? 1 : 0)) != 0;
  }

  public async Task InsertAsync(HireBookingRecord bookingRecord)
  {
    bookingRecord.CreatedOnUtc = DateTime.UtcNow;
    bookingRecord.UpdatedOnUtc = bookingRecord.CreatedOnUtc;
    HireBookingRecord hireBookingRecord = bookingRecord;
    if (hireBookingRecord.AdminNote == null)
    {
      string empty;
      hireBookingRecord.AdminNote = empty = string.Empty;
    }
    await this._hireBookingRecordRepository.InsertAsync(bookingRecord, true);
  }

  public async Task UpdateAsync(HireBookingRecord bookingRecord)
  {
    bookingRecord.UpdatedOnUtc = DateTime.UtcNow;
    HireBookingRecord hireBookingRecord = bookingRecord;
    if (hireBookingRecord.AdminNote == null)
    {
      string empty;
      hireBookingRecord.AdminNote = empty = string.Empty;
    }
    await this._hireBookingRecordRepository.UpdateAsync(bookingRecord, true);
  }

  public async Task<(bool Saved, string Error)> SaveValidatedAsync(
    HireBookingRecord bookingRecord,
    int? existingRecordId = null,
    bool includeConflictCheck = true)
  {
    using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, new TransactionOptions()
    {
      IsolationLevel = IsolationLevel.Serializable
    }, TransactionScopeAsyncFlowOption.Enabled))
    {
      (bool, string) valueTuple = await this.ValidateAsync(bookingRecord, existingRecordId, includeConflictCheck);
      if (!valueTuple.Item1)
        return (false, valueTuple.Item2);
      if (existingRecordId.HasValue && existingRecordId.Value > 0)
        await this.UpdateAsync(bookingRecord);
      else
        await this.InsertAsync(bookingRecord);
      scope.Complete();
      return (true, string.Empty);
    }
  }

  public async Task DeleteAsync(HireBookingRecord bookingRecord)
  {
    await this._hireBookingRecordRepository.DeleteAsync(bookingRecord, true);
  }

  private DateTime GetEffectiveBlockStart(HireBookingRecord record)
  {
    bool applyBuffer = record.Status == HireAvailabilityState.FullyBooked;
    return this.GetEffectiveBlockWindow(record.StartUtc, record.EndUtc, applyBuffer).StartUtc;
  }

  private DateTime GetEffectiveBlockEnd(HireBookingRecord record)
  {
    bool applyBuffer = record.Status == HireAvailabilityState.FullyBooked;
    return this.GetEffectiveBlockWindow(record.StartUtc, record.EndUtc, applyBuffer).EndUtc;
  }

  private (DateTime StartUtc, DateTime EndUtc) GetEffectiveBlockWindow(
    DateTime startUtc,
    DateTime endUtc,
    bool applyBuffer)
  {
    DateTime userTime1 = this._dateTimeHelper.ConvertToUserTime(startUtc, TimeZoneInfo.Utc, this._dateTimeHelper.DefaultStoreTimeZone);
    DateTime userTime2 = this._dateTimeHelper.ConvertToUserTime(endUtc, TimeZoneInfo.Utc, this._dateTimeHelper.DefaultStoreTimeZone);
    DateTime dateTime1 = applyBuffer ? userTime1.AddHours((double) -this._hireManagementSettings.BufferHoursBefore) : userTime1;
    DateTime dateTime2 = applyBuffer ? userTime2.AddHours((double) this._hireManagementSettings.BufferHoursAfter) : userTime2;
    return (this._dateTimeHelper.ConvertToUtcTime(DateTime.SpecifyKind(dateTime1, DateTimeKind.Unspecified), this._dateTimeHelper.DefaultStoreTimeZone), this._dateTimeHelper.ConvertToUtcTime(DateTime.SpecifyKind(dateTime2, DateTimeKind.Unspecified), this._dateTimeHelper.DefaultStoreTimeZone));
  }

  private (DateTime StartUtc, DateTime EndUtc) BuildDurationWindowUtc(
    DateTime startStoreDate,
    int durationDays)
  {
    int num = durationDays < 1 ? 1 : durationDays;
    TimeSpan opens = this.GetOperatingWindow(startStoreDate.DayOfWeek).Opens;
    DateTime dateTime1 = startStoreDate.AddDays((double) (num - 1));
    TimeSpan closes = this.GetOperatingWindow(dateTime1.DayOfWeek).Closes;
    DateTime dateTime2 = DateTime.SpecifyKind(startStoreDate.Date.Add(opens), DateTimeKind.Unspecified);
    DateTime dateTime3 = DateTime.SpecifyKind(dateTime1.Date.Add(closes), DateTimeKind.Unspecified);
    return (this._dateTimeHelper.ConvertToUtcTime(dateTime2, this._dateTimeHelper.DefaultStoreTimeZone), this._dateTimeHelper.ConvertToUtcTime(dateTime3, this._dateTimeHelper.DefaultStoreTimeZone));
  }

  private bool IsOutsideBusinessHours(DateTime localDateTime)
  {
    (TimeSpan Opens, TimeSpan Closes) = this.GetOperatingWindow(localDateTime.DayOfWeek);
    TimeSpan timeOfDay = localDateTime.TimeOfDay;
    return timeOfDay < Opens || timeOfDay > Closes;
  }

  private (TimeSpan Opens, TimeSpan Closes) GetOperatingWindow(DayOfWeek dayOfWeek)
  {
    string str1;
    switch (dayOfWeek)
    {
      case DayOfWeek.Monday:
        str1 = this._hireManagementSettings.MondayOpen;
        break;
      case DayOfWeek.Tuesday:
        str1 = this._hireManagementSettings.TuesdayOpen;
        break;
      case DayOfWeek.Wednesday:
        str1 = this._hireManagementSettings.WednesdayOpen;
        break;
      case DayOfWeek.Thursday:
        str1 = this._hireManagementSettings.ThursdayOpen;
        break;
      case DayOfWeek.Friday:
        str1 = this._hireManagementSettings.FridayOpen;
        break;
      case DayOfWeek.Saturday:
        str1 = this._hireManagementSettings.SaturdayOpen;
        break;
      default:
        str1 = this._hireManagementSettings.SundayOpen;
        break;
    }
    string str2 = str1;
    string str3;
    switch (dayOfWeek)
    {
      case DayOfWeek.Monday:
        str3 = this._hireManagementSettings.MondayClose;
        break;
      case DayOfWeek.Tuesday:
        str3 = this._hireManagementSettings.TuesdayClose;
        break;
      case DayOfWeek.Wednesday:
        str3 = this._hireManagementSettings.WednesdayClose;
        break;
      case DayOfWeek.Thursday:
        str3 = this._hireManagementSettings.ThursdayClose;
        break;
      case DayOfWeek.Friday:
        str3 = this._hireManagementSettings.FridayClose;
        break;
      case DayOfWeek.Saturday:
        str3 = this._hireManagementSettings.SaturdayClose;
        break;
      default:
        str3 = this._hireManagementSettings.SundayClose;
        break;
    }
    string str4 = str3;
    TimeSpan time;
    if (!HireBookingService.TryParseTime(str2, out time))
      time = TimeSpan.Zero;
    if (!HireBookingService.TryParseTime(str4, out TimeSpan closeTime))
      closeTime = new TimeSpan(23, 59, 0);
    return (time, closeTime);
  }

  private static bool TryParseTime(string value, out TimeSpan time)
  {
    return TimeSpan.TryParseExact(value, new string[3]
    {
      "hh\\:mm",
      "h\\:mm",
      "hh\\:mm\\:ss"
    }, (IFormatProvider) CultureInfo.InvariantCulture, out time);
  }

  private static bool IncludesSunday(DateTime startLocal, DateTime endLocal)
  {
    DateTime dateTime = startLocal.Date;
    for (DateTime date = endLocal.Date; dateTime <= date; dateTime = dateTime.AddDays(1.0))
    {
      if (dateTime.DayOfWeek == DayOfWeek.Sunday)
        return true;
    }
    return false;
  }

  private static bool Intersects(DateTime aStart, DateTime aEnd, DateTime bStart, DateTime bEnd)
  {
    return aStart <= bEnd && bStart <= aEnd;
  }
}
