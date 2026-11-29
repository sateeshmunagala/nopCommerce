// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.Controllers.HirePublicController
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

using Microsoft.AspNetCore.Mvc;
using Nop.Core.Domain.Catalog;
using Nop.Plugin.Misc.HireManagement.Models.Front;
using Nop.Plugin.Misc.HireManagement.Services;
using Nop.Services.Catalog;
using Nop.Services.Helpers;
using Nop.Web.Framework.Controllers;
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

#nullable enable
namespace Nop.Plugin.Misc.HireManagement.Controllers;

public class HirePublicController : BasePluginController
{
  private const int MaxDurationDays = 90;
  private const int PastYearsAllowed = 1;
  private const int FutureYearsAllowed = 2;
  private readonly 
  #nullable disable
  IHireBookingService _hireBookingService;
  private readonly IProductService _productService;
  private readonly IDateTimeHelper _dateTimeHelper;

  public HirePublicController(
    IHireBookingService hireBookingService,
    IProductService productService,
    IDateTimeHelper dateTimeHelper)
  {
    this._hireBookingService = hireBookingService;
    this._productService = productService;
    this._dateTimeHelper = dateTimeHelper;
  }

  public async Task<IActionResult> Availability(
    int productId = 0,
    int? year = null,
    int? month = null,
    int durationDays = 1)
  {
    DateTime userTime = this._dateTimeHelper.ConvertToUserTime(DateTime.UtcNow, TimeZoneInfo.Utc, this._dateTimeHelper.DefaultStoreTimeZone);
    int num1 = userTime.Year - 1;
    int num2 = userTime.Year + 2;
    int? nullable = year;
    int num3 = nullable ?? userTime.Year;
    int num4 = num3 < num1 || num3 > num2 ? userTime.Year : num3;
    nullable = month;
    int num5 = nullable ?? userTime.Month;
    int num6 = num5 < 1 || num5 > 12 ? userTime.Month : num5;
    int num7 = durationDays < 1 ? 1 : Math.Min(durationDays, 90);
    HireAvailabilityRequestModel request = new HireAvailabilityRequestModel()
    {
      ProductId = productId,
      Year = num4,
      Month = num6,
      DurationDays = num7
    };
    HireAvailabilityViewModel model = new HireAvailabilityViewModel()
    {
      Request = request
    };
    if (request.ProductId <= 0)
      return (IActionResult) ((Controller) this).View("~/Plugins/Misc.HireManagement/Views/Public/Availability.cshtml", (object) model);
    Product productByIdAsync = await this._productService.GetProductByIdAsync(request.ProductId);
    if (productByIdAsync == null || productByIdAsync.Deleted || !productByIdAsync.Published)
      return (IActionResult) ((Controller) this).View("~/Plugins/Misc.HireManagement/Views/Public/Availability.cshtml", (object) model);
    model.ProductFound = true;
    model.ProductName = productByIdAsync.Name;
    HireAvailabilityViewModel availabilityViewModel = model;
    availabilityViewModel.Days = await this._hireBookingService.GetMonthlyAvailabilityForDurationAsync(request.ProductId, request.Year, request.Month, request.DurationDays);
    availabilityViewModel = (HireAvailabilityViewModel) null;
    return (IActionResult) ((Controller) this).View("~/Plugins/Misc.HireManagement/Views/Public/Availability.cshtml", (object) model);
  }

  [HttpPost]
  public async Task<IActionResult> ValidateRentalSelection(
    int productId,
    string startDateTime,
    string endDateTime)
  {
    Product productByIdAsync = await this._productService.GetProductByIdAsync(productId);
    if (productByIdAsync == null || productByIdAsync.Deleted || !productByIdAsync.Published)
      return (IActionResult) ((Controller) this).Json((object) new
      {
        isAvailable = false,
        message = "Product is not available."
      });
    DateTime parsed1;
    DateTime parsed2;
    if (!HirePublicController.TryParseStoreDateTime(startDateTime, out parsed1) || !HirePublicController.TryParseStoreDateTime(endDateTime, out parsed2))
      return (IActionResult) ((Controller) this).Json((object) new
      {
        isAvailable = false,
        message = "Select a valid rental start and end date/time."
      });
    if (parsed2 <= parsed1)
      return (IActionResult) ((Controller) this).Json((object) new
      {
        isAvailable = false,
        message = "End date/time must be later than start date/time."
      });
    DateTime userTime = this._dateTimeHelper.ConvertToUserTime(DateTime.UtcNow, TimeZoneInfo.Utc, this._dateTimeHelper.DefaultStoreTimeZone);
    if (parsed1 < userTime)
      return (IActionResult) ((Controller) this).Json((object) new
      {
        isAvailable = false,
        message = "Start date/time cannot be in the past."
      });
    DateTime utcTime1 = this._dateTimeHelper.ConvertToUtcTime(DateTime.SpecifyKind(parsed1, DateTimeKind.Unspecified), this._dateTimeHelper.DefaultStoreTimeZone);
    DateTime utcTime2 = this._dateTimeHelper.ConvertToUtcTime(DateTime.SpecifyKind(parsed2, DateTimeKind.Unspecified), this._dateTimeHelper.DefaultStoreTimeZone);
    bool flag = await this._hireBookingService.IsSelectionAvailableAsync(productId, utcTime1, utcTime2);
    return (IActionResult) ((Controller) this).Json((object) new
    {
      isAvailable = flag,
      message = (flag ? string.Empty : "Those dates are fully booked or unavailable, including buffer time. Please choose different dates.")
    });
  }

  [HttpGet]
  public async Task<IActionResult> MonthlyAvailability(
    int productId,
    int year,
    int month,
    int durationDays = 1)
  {
    bool flag = productId <= 0;
    if (!flag)
      flag = month < 1 || month > 12;
    if (flag)
      return (IActionResult) ((Controller) this).Json((object) new
      {
        success = false,
        days = Array.Empty<object>()
      });
    DateTime userTime = this._dateTimeHelper.ConvertToUserTime(DateTime.UtcNow, TimeZoneInfo.Utc, this._dateTimeHelper.DefaultStoreTimeZone);
    int num1 = userTime.Year - 1;
    int num2 = userTime.Year + 2;
    if (year < num1 || year > num2)
      return (IActionResult) ((Controller) this).Json((object) new
      {
        success = false,
        days = Array.Empty<object>()
      });
    if (durationDays < 1 || durationDays > 90)
      return (IActionResult) ((Controller) this).Json((object) new
      {
        success = false,
        days = Array.Empty<object>()
      });
    Product productByIdAsync = await this._productService.GetProductByIdAsync(productId);
    return productByIdAsync == null || productByIdAsync.Deleted || !productByIdAsync.Published ? (IActionResult) ((Controller) this).Json((object) new
    {
      success = false,
      days = Array.Empty<object>()
    }) : (IActionResult) ((Controller) this).Json((object) new
    {
      success = true,
      days = (await this._hireBookingService.GetMonthlyAvailabilityForDurationAsync(productId, year, month, durationDays)).Select(day => new
      {
        date = day.Date.ToString("yyyy-MM-dd", (IFormatProvider) CultureInfo.InvariantCulture),
        state = day.State.ToString(),
        stateId = (int) day.State
      })
    });
  }

  private static bool TryParseStoreDateTime(string value, out DateTime parsed)
  {
    return DateTime.TryParseExact(value, new string[2]
    {
      "yyyy-MM-ddTHH:mm",
      "yyyy-MM-ddTHH:mm:ss"
    }, (IFormatProvider) CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed) || DateTime.TryParse(value, (IFormatProvider) CultureInfo.CurrentCulture, DateTimeStyles.None, out parsed);
  }
}
