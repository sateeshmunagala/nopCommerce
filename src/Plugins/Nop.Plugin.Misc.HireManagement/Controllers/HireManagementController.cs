// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.Controllers.HireManagementController
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Orders;
using Nop.Plugin.Misc.HireManagement.Domain;
using Nop.Plugin.Misc.HireManagement.Models;
using Nop.Plugin.Misc.HireManagement.Models.Admin;
using Nop.Plugin.Misc.HireManagement.Services;
using Nop.Services.Catalog;
using Nop.Services.Configuration;
using Nop.Services.Customers;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Orders;
using Nop.Services.Security;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

#nullable enable
namespace Nop.Plugin.Misc.HireManagement.Controllers;

[AutoValidateAntiforgeryToken]
[AuthorizeAdmin(false)]
[Area("Admin")]
public class HireManagementController : BasePluginController
{
  private readonly 
  #nullable disable
  IHireBookingService _hireBookingService;
  private readonly ILocalizationService _localizationService;
  private readonly INotificationService _notificationService;
  private readonly IOrderService _orderService;
  private readonly IProductService _productService;
  private readonly ICustomerService _customerService;
  private readonly IDateTimeHelper _dateTimeHelper;
  private readonly ISettingService _settingService;
  private readonly IHireOrderSyncService _hireOrderSyncService;

  public HireManagementController(
    IHireBookingService hireBookingService,
    ILocalizationService localizationService,
    INotificationService notificationService,
    IOrderService orderService,
    IProductService productService,
    ICustomerService customerService,
    IDateTimeHelper dateTimeHelper,
    ISettingService settingService,
    IHireOrderSyncService hireOrderSyncService)
  {
    this._hireBookingService = hireBookingService;
    this._localizationService = localizationService;
    this._notificationService = notificationService;
    this._orderService = orderService;
    this._productService = productService;
    this._customerService = customerService;
    this._dateTimeHelper = dateTimeHelper;
    this._settingService = settingService;
    this._hireOrderSyncService = hireOrderSyncService;
  }

  [CheckPermission(StandardPermission.Configuration.MANAGE_PLUGINS)]
  public async Task<IActionResult> Configure(
    int productId = 0,
    int? year = null,
    int? month = null,
    string productSearchTerm = "",
    int? editRecordId = null)
  {
    DateTime nowStoreTime = this._dateTimeHelper.ConvertToUserTime(DateTime.UtcNow, TimeZoneInfo.Utc, this._dateTimeHelper.DefaultStoreTimeZone);
    HireManagementSettings settings = await this._settingService.LoadSettingAsync<HireManagementSettings>(0);
    (TimeSpan Opens, TimeSpan Closes) = HireManagementController.GetOperatingWindowForDate(settings, nowStoreTime.Date);
    ConfigurationModel configurationModel = new ConfigurationModel();
    configurationModel.ProductId = productId;
    configurationModel.ProductSearchTerm = productSearchTerm ?? string.Empty;
    int? nullable = year;
    configurationModel.Year = nullable ?? nowStoreTime.Year;
    nullable = month;
    configurationModel.Month = nullable ?? nowStoreTime.Month;
    configurationModel.StatusId = 2;
    DateTime date = nowStoreTime.Date;
    configurationModel.StartUtc = date.Add(Opens);
    date = nowStoreTime.Date;
    configurationModel.EndUtc = date.Add(Closes);
    configurationModel.Quantity = 1;
    ConfigurationModel model = configurationModel;
    if (!year.HasValue)
      model.Year = nowStoreTime.Year;
    if (!month.HasValue)
      model.Month = nowStoreTime.Month;
    HireManagementController.MapSettingsToModel(settings, model);
    HireManagementController.PrepareStatusList(model);
    await this.PopulateAvailableProductsAsync(model);
    if (editRecordId.HasValue && editRecordId.Value > 0)
      await this.PopulateEditRecordAsync(model, editRecordId.Value);
    if (model.ProductId > 0)
    {
      Product productByIdAsync = await this._productService.GetProductByIdAsync(model.ProductId);
      model.ProductName = productByIdAsync?.Name ?? string.Empty;
      if (productByIdAsync != null)
        await this.PopulateDiaryAndRowsAsync(model, productByIdAsync);
    }
    IActionResult actionResult = (IActionResult) ((Controller) this).View("~/Plugins/Misc.HireManagement/Views/Admin/Configure.cshtml", (object) model);
    model = (ConfigurationModel) null;
    return actionResult;
  }

  [CheckPermission(StandardPermission.Configuration.MANAGE_PLUGINS)]
  public async Task<IActionResult> EditRecord(
    int recordId,
    int productId,
    int year,
    int month,
    string productSearchTerm = "")
  {
    return await this.Configure(productId, new int?(year), new int?(month), productSearchTerm, new int?(recordId));
  }

  [HttpPost]
  [ActionName("Configure")]
  [FormValueRequired(new string[] {"save-record"})]
  [CheckPermission(StandardPermission.Configuration.MANAGE_PLUGINS)]
  public async Task<IActionResult> SaveRecord(ConfigurationModel model)
  {
    HireManagementController.PrepareStatusList(model);
    await this.PopulateAvailableProductsAsync(model);
    Product product = await this._productService.GetProductByIdAsync(model.ProductId);
    INotificationService inotificationService;
    if (product == null)
    {
      inotificationService = this._notificationService;
      inotificationService.ErrorNotification(await this._localizationService.GetResourceAsync("Plugins.Misc.HireManagement.Messages.ProductNotFound"), true, 0);
      inotificationService = (INotificationService) null;
      return await this.Configure(model.ProductId, new int?(model.Year), new int?(model.Month));
    }
    if (model.Quantity < 1)
      model.Quantity = 1;
    if (model.Quantity > product.StockQuantity)
    {
      this._notificationService.ErrorNotification($"Quantity cannot exceed current stock ({product.StockQuantity}).", true, 0);
      await this.PopulateDiaryAndRowsAsync(model, product);
      return (IActionResult) ((Controller) this).View("~/Plugins/Misc.HireManagement/Views/Admin/Configure.cshtml", (object) model);
    }
    DateTime normalizedStartUtc = this.ConvertStoreTimeToUtc(model.StartUtc);
    DateTime normalizedEndUtc = this.ConvertStoreTimeToUtc(model.EndUtc);
    bool requiresSurchargeReview = this._hireBookingService.RequiresSurchargeReview(model.StartUtc, model.EndUtc);
    model.IsSurchargeReviewRequired = requiresSurchargeReview;
    ConfigurationModel configurationModel = model;
    string str;
    if (requiresSurchargeReview)
      str = await this._localizationService.GetResourceAsync("Plugins.Misc.HireManagement.Messages.SurchargeReviewRequired");
    else
      str = string.Empty;
    configurationModel.SurchargeReviewNote = str;
    configurationModel = (ConfigurationModel) null;
    HireBookingRecord existingRecord;
    string conflictWarning;
    if (model.RecordId > 0)
    {
      existingRecord = await this._hireBookingService.GetByIdAsync(model.RecordId);
      if (existingRecord == null)
      {
        HireBookingRecord newRecordFromMissingId = new HireBookingRecord()
        {
          ProductId = model.ProductId,
          StatusId = model.StatusId,
          StartUtc = normalizedStartUtc,
          EndUtc = normalizedEndUtc,
          CustomerId = model.CustomerId,
          OrderId = model.OrderId,
          OrderItemId = model.OrderItemId,
          PaidAmount = model.PaidAmount,
          Quantity = model.Quantity,
          AdminNote = model.AdminNote
        };
        (bool, string) valueTuple = await this._hireBookingService.ValidateAsync(newRecordFromMissingId, includeConflictCheck: false);
        if (!valueTuple.Item1)
        {
          this._notificationService.ErrorNotification(valueTuple.Item2, true, 0);
          await this.PopulateDiaryAndRowsAsync(model, product);
          return (IActionResult) ((Controller) this).View("~/Plugins/Misc.HireManagement/Views/Admin/Configure.cshtml", (object) model);
        }
        string createConflictWarning = await this._hireBookingService.GetConflictWarningAsync(newRecordFromMissingId);
        await this._hireBookingService.InsertAsync(newRecordFromMissingId);
        inotificationService = this._notificationService;
        inotificationService.WarningNotification(await this._localizationService.GetResourceAsync("Plugins.Misc.HireManagement.Messages.RecordIdNotFoundCreated"), true, 0);
        inotificationService = (INotificationService) null;
        if (!string.IsNullOrEmpty(createConflictWarning))
        {
          inotificationService = this._notificationService;
          inotificationService.WarningNotification(await this._localizationService.GetResourceAsync("Plugins.Misc.HireManagement.Messages.PotentialConflictSaved"), true, 0);
          inotificationService = (INotificationService) null;
        }
        if (requiresSurchargeReview)
        {
          inotificationService = this._notificationService;
          inotificationService.WarningNotification(await this._localizationService.GetResourceAsync("Plugins.Misc.HireManagement.Messages.SurchargeReviewRequired"), true, 0);
          inotificationService = (INotificationService) null;
        }
        return (IActionResult) ((ControllerBase) this).RedirectToAction("Configure", (object) new
        {
          productId = model.ProductId,
          year = model.Year,
          month = model.Month,
          productSearchTerm = model.ProductSearchTerm
        });
      }
      existingRecord.ProductId = model.ProductId;
      existingRecord.StatusId = model.StatusId;
      existingRecord.StartUtc = normalizedStartUtc;
      existingRecord.EndUtc = normalizedEndUtc;
      existingRecord.CustomerId = model.CustomerId;
      existingRecord.OrderId = model.OrderId;
      existingRecord.OrderItemId = model.OrderItemId;
      existingRecord.PaidAmount = model.PaidAmount;
      existingRecord.Quantity = model.Quantity;
      existingRecord.AdminNote = model.AdminNote;
      (bool, string) valueTuple1 = await this._hireBookingService.ValidateAsync(existingRecord, new int?(existingRecord.Id), false);
      if (!valueTuple1.Item1)
      {
        this._notificationService.ErrorNotification(valueTuple1.Item2, true, 0);
        await this.PopulateDiaryAndRowsAsync(model, product);
        return (IActionResult) ((Controller) this).View("~/Plugins/Misc.HireManagement/Views/Admin/Configure.cshtml", (object) model);
      }
      conflictWarning = await this._hireBookingService.GetConflictWarningAsync(existingRecord, new int?(existingRecord.Id));
      await this._hireBookingService.UpdateAsync(existingRecord);
      inotificationService = this._notificationService;
      inotificationService.SuccessNotification(await this._localizationService.GetResourceAsync("Plugins.Misc.HireManagement.Messages.RecordUpdated"), true, 0);
      inotificationService = (INotificationService) null;
      if (!string.IsNullOrEmpty(conflictWarning))
      {
        inotificationService = this._notificationService;
        inotificationService.WarningNotification(await this._localizationService.GetResourceAsync("Plugins.Misc.HireManagement.Messages.PotentialConflictSaved"), true, 0);
        inotificationService = (INotificationService) null;
      }
      existingRecord = (HireBookingRecord) null;
      conflictWarning = (string) null;
    }
    else
    {
      existingRecord = new HireBookingRecord()
      {
        ProductId = model.ProductId,
        StatusId = model.StatusId,
        StartUtc = normalizedStartUtc,
        EndUtc = normalizedEndUtc,
        CustomerId = model.CustomerId,
        OrderId = model.OrderId,
        OrderItemId = model.OrderItemId,
        PaidAmount = model.PaidAmount,
        Quantity = model.Quantity,
        AdminNote = model.AdminNote
      };
      (bool, string) valueTuple = await this._hireBookingService.ValidateAsync(existingRecord, includeConflictCheck: false);
      if (!valueTuple.Item1)
      {
        this._notificationService.ErrorNotification(valueTuple.Item2, true, 0);
        await this.PopulateDiaryAndRowsAsync(model, product);
        return (IActionResult) ((Controller) this).View("~/Plugins/Misc.HireManagement/Views/Admin/Configure.cshtml", (object) model);
      }
      conflictWarning = await this._hireBookingService.GetConflictWarningAsync(existingRecord);
      await this._hireBookingService.InsertAsync(existingRecord);
      inotificationService = this._notificationService;
      inotificationService.SuccessNotification(await this._localizationService.GetResourceAsync("Plugins.Misc.HireManagement.Messages.RecordAdded"), true, 0);
      inotificationService = (INotificationService) null;
      if (!string.IsNullOrEmpty(conflictWarning))
      {
        inotificationService = this._notificationService;
        inotificationService.WarningNotification(await this._localizationService.GetResourceAsync("Plugins.Misc.HireManagement.Messages.PotentialConflictSaved"), true, 0);
        inotificationService = (INotificationService) null;
      }
      existingRecord = (HireBookingRecord) null;
      conflictWarning = (string) null;
    }
    if (requiresSurchargeReview)
    {
      inotificationService = this._notificationService;
      inotificationService.WarningNotification(await this._localizationService.GetResourceAsync("Plugins.Misc.HireManagement.Messages.SurchargeReviewRequired"), true, 0);
      inotificationService = (INotificationService) null;
    }
    return (IActionResult) ((ControllerBase) this).RedirectToAction("Configure", (object) new
    {
      productId = model.ProductId,
      year = model.Year,
      month = model.Month,
      productSearchTerm = model.ProductSearchTerm
    });
  }

  [HttpPost]
  [ActionName("Configure")]
  [FormValueRequired(new string[] {"delete-record"})]
  [CheckPermission(StandardPermission.Configuration.MANAGE_PLUGINS)]
  public async Task<IActionResult> DeleteRecord(ConfigurationModel model)
  {
    if (model.RecordId <= 0)
    {
      this._notificationService.ErrorNotification("Enter a Record ID to delete.", true, 0);
      return (IActionResult) ((ControllerBase) this).RedirectToAction("Configure", (object) new
      {
        productId = model.ProductId,
        year = model.Year,
        month = model.Month,
        productSearchTerm = model.ProductSearchTerm
      });
    }
    HireBookingRecord byIdAsync = await this._hireBookingService.GetByIdAsync(model.RecordId);
    INotificationService inotificationService;
    if (byIdAsync == null)
    {
      inotificationService = this._notificationService;
      inotificationService.ErrorNotification(await this._localizationService.GetResourceAsync("Plugins.Misc.HireManagement.Messages.RecordNotFound"), true, 0);
      inotificationService = (INotificationService) null;
      return (IActionResult) ((ControllerBase) this).RedirectToAction("Configure", (object) new
      {
        productId = model.ProductId,
        year = model.Year,
        month = model.Month,
        productSearchTerm = model.ProductSearchTerm
      });
    }
    await this._hireBookingService.DeleteAsync(byIdAsync);
    inotificationService = this._notificationService;
    inotificationService.SuccessNotification(await this._localizationService.GetResourceAsync("Plugins.Misc.HireManagement.Messages.RecordDeleted"), true, 0);
    inotificationService = (INotificationService) null;
    return (IActionResult) ((ControllerBase) this).RedirectToAction("Configure", (object) new
    {
      productId = model.ProductId,
      year = model.Year,
      month = model.Month,
      productSearchTerm = model.ProductSearchTerm
    });
  }

  [HttpPost]
  [ActionName("Configure")]
  [FormValueRequired(new string[] {"save-settings"})]
  [CheckPermission(StandardPermission.Configuration.MANAGE_PLUGINS)]
  public async Task<IActionResult> SaveSettings(ConfigurationModel model)
  {
    HireManagementSettings managementSettings = await this._settingService.LoadSettingAsync<HireManagementSettings>(0);
    managementSettings.BufferHoursBefore = model.BufferHoursBefore;
    managementSettings.BufferHoursAfter = model.BufferHoursAfter;
    managementSettings.MondayOpen = model.MondayOpen ?? string.Empty;
    managementSettings.MondayClose = model.MondayClose ?? string.Empty;
    managementSettings.TuesdayOpen = model.TuesdayOpen ?? string.Empty;
    managementSettings.TuesdayClose = model.TuesdayClose ?? string.Empty;
    managementSettings.WednesdayOpen = model.WednesdayOpen ?? string.Empty;
    managementSettings.WednesdayClose = model.WednesdayClose ?? string.Empty;
    managementSettings.ThursdayOpen = model.ThursdayOpen ?? string.Empty;
    managementSettings.ThursdayClose = model.ThursdayClose ?? string.Empty;
    managementSettings.FridayOpen = model.FridayOpen ?? string.Empty;
    managementSettings.FridayClose = model.FridayClose ?? string.Empty;
    managementSettings.SaturdayOpen = model.SaturdayOpen ?? string.Empty;
    managementSettings.SaturdayClose = model.SaturdayClose ?? string.Empty;
    managementSettings.SundayOpen = model.SundayOpen ?? string.Empty;
    managementSettings.SundayClose = model.SundayClose ?? string.Empty;
    await this._settingService.SaveSettingAsync<HireManagementSettings>(managementSettings, 0);
    INotificationService inotificationService = this._notificationService;
    inotificationService.SuccessNotification(await this._localizationService.GetResourceAsync("Admin.Plugins.Saved"), true, 0);
    inotificationService = (INotificationService) null;
    return (IActionResult) ((ControllerBase) this).RedirectToAction("Configure", (object) new
    {
      productId = model.ProductId,
      year = model.Year,
      month = model.Month,
      productSearchTerm = model.ProductSearchTerm
    });
  }

  [HttpPost]
  [ActionName("Configure")]
  [FormValueRequired(new string[] {"sync-order-bookings"})]
  [CheckPermission(StandardPermission.Configuration.MANAGE_PLUGINS)]
  public async Task<IActionResult> SyncOrderBookings(ConfigurationModel model)
  {
    if (model.ProductId <= 0)
    {
      this._notificationService.ErrorNotification("Select a product before syncing order bookings.", true, 0);
      return (IActionResult) ((ControllerBase) this).RedirectToAction("Configure", (object) new
      {
        productId = model.ProductId,
        year = model.Year,
        month = model.Month,
        productSearchTerm = model.ProductSearchTerm
      });
    }
    int num = await this._hireOrderSyncService.SyncProductMonthAsync(model.ProductId, model.Year, model.Month);
    if (num > 0)
      this._notificationService.SuccessNotification($"Imported {num} booking record(s) from existing website orders.", true, 0);
    else
      this._notificationService.WarningNotification("No website rental bookings were found to import for the selected product/month.", true, 0);
    return (IActionResult) ((ControllerBase) this).RedirectToAction("Configure", (object) new
    {
      productId = model.ProductId,
      year = model.Year,
      month = model.Month,
      productSearchTerm = model.ProductSearchTerm
    });
  }

  private async Task PopulateDiaryAndRowsAsync(ConfigurationModel model, Product product)
  {
    model.ProductName = product.Name;
    int num1 = await this._hireOrderSyncService.SyncProductMonthAsync(model.ProductId, model.Year, model.Month);
    model.DiaryDays = (IList<HireDiaryDayModel>) (await this._hireBookingService.GetMonthlyAvailabilityAsync(model.ProductId, model.Year, model.Month)).Select<HireAvailabilityDay, HireDiaryDayModel>((Func<HireAvailabilityDay, HireDiaryDayModel>) (day => new HireDiaryDayModel()
    {
      Date = day.Date,
      State = day.State,
      TotalQuantity = day.TotalQuantity,
      AffectedQuantity = day.AffectedQuantity,
      RemainingQuantity = day.RemainingQuantity
    })).ToList<HireDiaryDayModel>();
    IList<HireBookingRecord> productAndMonthAsync = await this._hireBookingService.GetByProductAndMonthAsync(model.ProductId, model.Year, model.Month);
    List<HireBookingRowModel> rows = new List<HireBookingRowModel>(productAndMonthAsync.Count);
    foreach (HireBookingRecord record in (IEnumerable<HireBookingRecord>) productAndMonthAsync)
    {
      DateTime recordStartStoreTime = this._dateTimeHelper.ConvertToUserTime(record.StartUtc, TimeZoneInfo.Utc, this._dateTimeHelper.DefaultStoreTimeZone);
      DateTime recordEndStoreTime = this._dateTimeHelper.ConvertToUserTime(record.EndUtc, TimeZoneInfo.Utc, this._dateTimeHelper.DefaultStoreTimeZone);
      string customerEmail = string.Empty;
      int? nullable = record.CustomerId;
      if (nullable.HasValue)
      {
        ICustomerService customerService = this._customerService;
        nullable = record.CustomerId;
        int num2 = nullable.Value;
        customerEmail = (await customerService.GetCustomerByIdAsync(num2))?.Email ?? string.Empty;
      }
      Decimal paidAmount = record.PaidAmount;
      nullable = record.OrderId;
      if (nullable.HasValue)
      {
        IOrderService orderService = this._orderService;
        nullable = record.OrderId;
        int num3 = nullable.Value;
        Order orderByIdAsync = await orderService.GetOrderByIdAsync(num3);
        if (orderByIdAsync != null)
          paidAmount = orderByIdAsync.PaidDateUtc.HasValue ? orderByIdAsync.OrderTotal : record.PaidAmount;
      }
      rows.Add(new HireBookingRowModel()
      {
        Id = record.Id,
        Status = record.Status,
        StartUtc = recordStartStoreTime,
        EndUtc = recordEndStoreTime,
        CustomerId = record.CustomerId,
        CustomerEmail = customerEmail,
        OrderId = record.OrderId,
        OrderItemId = record.OrderItemId,
        PaidAmount = paidAmount,
        Quantity = record.Quantity,
        AdminNote = record.AdminNote ?? string.Empty,
        IsSurchargeReviewRequired = this._hireBookingService.RequiresSurchargeReview(recordStartStoreTime, recordEndStoreTime)
      });
      customerEmail = (string) null;
    }
    model.ExistingRecords = (IList<HireBookingRowModel>) rows;
    rows = (List<HireBookingRowModel>) null;
  }

  private async Task PopulateEditRecordAsync(ConfigurationModel model, int recordId)
  {
    HireBookingRecord byIdAsync = await this._hireBookingService.GetByIdAsync(recordId);
    if (byIdAsync == null)
      return;
    model.RecordId = byIdAsync.Id;
    model.ProductId = byIdAsync.ProductId;
    model.StatusId = byIdAsync.StatusId;
    model.StartUtc = this._dateTimeHelper.ConvertToUserTime(byIdAsync.StartUtc, TimeZoneInfo.Utc, this._dateTimeHelper.DefaultStoreTimeZone);
    model.EndUtc = this._dateTimeHelper.ConvertToUserTime(byIdAsync.EndUtc, TimeZoneInfo.Utc, this._dateTimeHelper.DefaultStoreTimeZone);
    model.CustomerId = byIdAsync.CustomerId;
    model.OrderId = byIdAsync.OrderId;
    model.OrderItemId = byIdAsync.OrderItemId;
    model.PaidAmount = byIdAsync.PaidAmount;
    model.Quantity = byIdAsync.Quantity < 1 ? 1 : byIdAsync.Quantity;
    model.AdminNote = byIdAsync.AdminNote ?? string.Empty;
    model.IsSurchargeReviewRequired = this._hireBookingService.RequiresSurchargeReview(model.StartUtc, model.EndUtc);
    ConfigurationModel configurationModel = model;
    string str;
    if (model.IsSurchargeReviewRequired)
      str = await this._localizationService.GetResourceAsync("Plugins.Misc.HireManagement.Messages.SurchargeReviewRequired");
    else
      str = string.Empty;
    configurationModel.SurchargeReviewNote = str;
    configurationModel = (ConfigurationModel) null;
  }

  private async Task PopulateAvailableProductsAsync(ConfigurationModel model)
  {
    IProductService productService = this._productService;
    string productSearchTerm = model.ProductSearchTerm;
    ProductType? nullable1 = new ProductType?();
    Decimal? nullable2 = new Decimal?();
    Decimal? nullable3 = new Decimal?();
    string str = productSearchTerm;
    bool? nullable4 = new bool?();
    model.AvailableProducts = (IList<SelectListItem>) ((IEnumerable<Product>) await productService.SearchProductsAsync(0, 50, (IList<int>) null, (IList<int>) null, 0, 0, 0, nullable1, false, false, nullable2, nullable3, 0, str, false, true, true, false, 0, (IList<SpecificationAttributeOption>) null, (ProductSortingEnum) 0, true, nullable4)).Select<Product, SelectListItem>((Func<Product, SelectListItem>) (product =>
    {
      return new SelectListItem()
      {
        Value = ((BaseEntity) product).Id.ToString(),
        Text = $"{product.Name} ({((BaseEntity) product).Id})",
        Selected = ((BaseEntity) product).Id == model.ProductId
      };
    })).ToList<SelectListItem>();
    if (model.ProductId > 0 && model.AvailableProducts.All(item => item.Value != model.ProductId.ToString()))
    {
      Product productByIdAsync = await this._productService.GetProductByIdAsync(model.ProductId);
      if (productByIdAsync != null)
      {
        IList<SelectListItem> availableProducts = model.AvailableProducts;
        SelectListItem selectListItem = new SelectListItem();
        selectListItem.Value = ((BaseEntity) productByIdAsync).Id.ToString();
        selectListItem.Text = $"{productByIdAsync.Name} ({((BaseEntity) productByIdAsync).Id})";
        selectListItem.Selected = true;
        availableProducts.Insert(0, selectListItem);
      }
    }
  }

  private DateTime ConvertStoreTimeToUtc(DateTime storeDateTime)
  {
    return this._dateTimeHelper.ConvertToUtcTime(DateTime.SpecifyKind(storeDateTime, DateTimeKind.Unspecified), this._dateTimeHelper.DefaultStoreTimeZone);
  }

  private static void MapSettingsToModel(HireManagementSettings settings, ConfigurationModel model)
  {
    model.BufferHoursBefore = settings.BufferHoursBefore;
    model.BufferHoursAfter = settings.BufferHoursAfter;
    model.MondayOpen = settings.MondayOpen;
    model.MondayClose = settings.MondayClose;
    model.TuesdayOpen = settings.TuesdayOpen;
    model.TuesdayClose = settings.TuesdayClose;
    model.WednesdayOpen = settings.WednesdayOpen;
    model.WednesdayClose = settings.WednesdayClose;
    model.ThursdayOpen = settings.ThursdayOpen;
    model.ThursdayClose = settings.ThursdayClose;
    model.FridayOpen = settings.FridayOpen;
    model.FridayClose = settings.FridayClose;
    model.SaturdayOpen = settings.SaturdayOpen;
    model.SaturdayClose = settings.SaturdayClose;
    model.SundayOpen = settings.SundayOpen;
    model.SundayClose = settings.SundayClose;
  }

  private static (TimeSpan Opens, TimeSpan Closes) GetOperatingWindowForDate(
    HireManagementSettings settings,
    DateTime date)
  {
    string str1;
    switch (date.DayOfWeek)
    {
      case DayOfWeek.Monday:
        str1 = settings.MondayOpen;
        break;
      case DayOfWeek.Tuesday:
        str1 = settings.TuesdayOpen;
        break;
      case DayOfWeek.Wednesday:
        str1 = settings.WednesdayOpen;
        break;
      case DayOfWeek.Thursday:
        str1 = settings.ThursdayOpen;
        break;
      case DayOfWeek.Friday:
        str1 = settings.FridayOpen;
        break;
      case DayOfWeek.Saturday:
        str1 = settings.SaturdayOpen;
        break;
      default:
        str1 = settings.SundayOpen;
        break;
    }
    string str2 = str1;
    string str3;
    switch (date.DayOfWeek)
    {
      case DayOfWeek.Monday:
        str3 = settings.MondayClose;
        break;
      case DayOfWeek.Tuesday:
        str3 = settings.TuesdayClose;
        break;
      case DayOfWeek.Wednesday:
        str3 = settings.WednesdayClose;
        break;
      case DayOfWeek.Thursday:
        str3 = settings.ThursdayClose;
        break;
      case DayOfWeek.Friday:
        str3 = settings.FridayClose;
        break;
      case DayOfWeek.Saturday:
        str3 = settings.SaturdayClose;
        break;
      default:
        str3 = settings.SundayClose;
        break;
    }
    string str4 = str3;
    TimeSpan time;
    if (!HireManagementController.TryParseTime(str2, out time))
      time = TimeSpan.Zero;
    if (!HireManagementController.TryParseTime(str4, out TimeSpan closeTime))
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

  private static void PrepareStatusList(ConfigurationModel model)
  {
    model.AvailableStatuses = new List<SelectListItem>
    {
      new()
      {
      Value = 2.ToString(),
      Text = HireAvailabilityState.FullyBooked.ToString(),
      Selected = model.StatusId == 2
      },
      new()
      {
      Value = 3.ToString(),
      Text = HireAvailabilityState.Unavailable.ToString(),
      Selected = model.StatusId == 3
      }
    };
  }
}
