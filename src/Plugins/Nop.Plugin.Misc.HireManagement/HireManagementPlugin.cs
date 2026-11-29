// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.HireManagementPlugin
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

using Nop.Core.Domain.Catalog;
using Nop.Services.Catalog;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Plugins;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

#nullable enable
namespace Nop.Plugin.Misc.HireManagement;

public class HireManagementPlugin : BasePlugin
{
  private const 
  #nullable disable
  string RentalTemplateName = "Rental";
  private const string RentalTemplateViewPath = "/Plugins/Misc.HireManagement/Views/Public/ProductTemplate.Rental.cshtml";
  private readonly IWebHelper _webHelper;
  private readonly ILocalizationService _localizationService;
  private readonly IProductTemplateService _productTemplateService;

  public HireManagementPlugin(
    IWebHelper webHelper,
    ILocalizationService localizationService,
    IProductTemplateService productTemplateService)
  {
    this._webHelper = webHelper;
    this._localizationService = localizationService;
    this._productTemplateService = productTemplateService;
  }

  public override string GetConfigurationPageUrl()
  {
    return this._webHelper.GetStoreLocation(new bool?()) + "Admin/HireManagement/Configure";
  }

  public override async Task InstallAsync()
  {
    ILocalizationService localizationService = this._localizationService;
    Dictionary<string, string> dictionary = new Dictionary<string, string>();
    dictionary["Plugins.Misc.HireManagement.Diary"] = "Hire diary";
    dictionary["Plugins.Misc.HireManagement.ManageEntry"] = "Manage booking/unavailability";
    dictionary["Plugins.Misc.HireManagement.Settings"] = "Hire configuration";
    dictionary["Plugins.Misc.HireManagement.Product"] = "Product";
    dictionary["Plugins.Misc.HireManagement.ExistingRecords"] = "Existing records";
    dictionary["Plugins.Misc.HireManagement.Actions.LoadDiary"] = "Load diary";
    dictionary["Plugins.Misc.HireManagement.Actions.SaveRecord"] = "Save record";
    dictionary["Plugins.Misc.HireManagement.Actions.DeleteRecord"] = "Delete record";
    dictionary["Plugins.Misc.HireManagement.Fields.ProductSearchTerm"] = "Product search";
    dictionary["Plugins.Misc.HireManagement.Fields.ProductId"] = "Product ID";
    dictionary["Plugins.Misc.HireManagement.Fields.Year"] = "Year";
    dictionary["Plugins.Misc.HireManagement.Fields.Month"] = "Month";
    dictionary["Plugins.Misc.HireManagement.Fields.RecordId"] = "Record ID (set > 0 to update)";
    dictionary["Plugins.Misc.HireManagement.Fields.Status"] = "Status";
    dictionary["Plugins.Misc.HireManagement.Fields.StartUtc"] = "Start (store time)";
    dictionary["Plugins.Misc.HireManagement.Fields.EndUtc"] = "End (store time)";
    dictionary["Plugins.Misc.HireManagement.Fields.CustomerId"] = "Customer ID";
    dictionary["Plugins.Misc.HireManagement.Fields.Customer"] = "Customer";
    dictionary["Plugins.Misc.HireManagement.Fields.OrderId"] = "Order ID";
    dictionary["Plugins.Misc.HireManagement.Fields.OrderItemId"] = "Order item ID";
    dictionary["Plugins.Misc.HireManagement.Fields.PaidAmount"] = "Paid amount";
    dictionary["Plugins.Misc.HireManagement.Fields.Quantity"] = "Quantity";
    dictionary["Plugins.Misc.HireManagement.Fields.SurchargeReview"] = "Surcharge review";
    dictionary["Plugins.Misc.HireManagement.Fields.AdminNote"] = "Admin note";
    dictionary["Plugins.Misc.HireManagement.Fields.BufferHoursBefore"] = "Buffer hours before hire";
    dictionary["Plugins.Misc.HireManagement.Fields.BufferHoursAfter"] = "Buffer hours after hire";
    dictionary["Plugins.Misc.HireManagement.Fields.MondayOpen"] = "Monday opening time (HH:mm)";
    dictionary["Plugins.Misc.HireManagement.Fields.MondayClose"] = "Monday closing time (HH:mm)";
    dictionary["Plugins.Misc.HireManagement.Fields.TuesdayOpen"] = "Tuesday opening time (HH:mm)";
    dictionary["Plugins.Misc.HireManagement.Fields.TuesdayClose"] = "Tuesday closing time (HH:mm)";
    dictionary["Plugins.Misc.HireManagement.Fields.WednesdayOpen"] = "Wednesday opening time (HH:mm)";
    dictionary["Plugins.Misc.HireManagement.Fields.WednesdayClose"] = "Wednesday closing time (HH:mm)";
    dictionary["Plugins.Misc.HireManagement.Fields.ThursdayOpen"] = "Thursday opening time (HH:mm)";
    dictionary["Plugins.Misc.HireManagement.Fields.ThursdayClose"] = "Thursday closing time (HH:mm)";
    dictionary["Plugins.Misc.HireManagement.Fields.FridayOpen"] = "Friday opening time (HH:mm)";
    dictionary["Plugins.Misc.HireManagement.Fields.FridayClose"] = "Friday closing time (HH:mm)";
    dictionary["Plugins.Misc.HireManagement.Fields.SaturdayOpen"] = "Saturday opening time (HH:mm)";
    dictionary["Plugins.Misc.HireManagement.Fields.SaturdayClose"] = "Saturday closing time (HH:mm)";
    dictionary["Plugins.Misc.HireManagement.Fields.SundayOpen"] = "Sunday opening time (HH:mm)";
    dictionary["Plugins.Misc.HireManagement.Fields.SundayClose"] = "Sunday closing time (HH:mm)";
    dictionary["Plugins.Misc.HireManagement.Messages.ProductNotFound"] = "Product not found.";
    dictionary["Plugins.Misc.HireManagement.Messages.RecordNotFound"] = "Record not found.";
    dictionary["Plugins.Misc.HireManagement.Messages.RecordIdNotFoundCreated"] = "Record ID was not found. A new record has been created using the entered details.";
    dictionary["Plugins.Misc.HireManagement.Messages.RecordAdded"] = "Hire record added.";
    dictionary["Plugins.Misc.HireManagement.Messages.RecordUpdated"] = "Hire record updated.";
    dictionary["Plugins.Misc.HireManagement.Messages.RecordDeleted"] = "Hire record deleted.";
    dictionary["Plugins.Misc.HireManagement.Messages.SurchargeReviewRequired"] = "This booking includes out-of-hours or Sunday timing. Review and agree any surcharge with the customer.";
    dictionary["Plugins.Misc.HireManagement.Messages.PotentialConflictSaved"] = "Potential conflict detected with an existing booking/unavailability record. This record was saved because admin conflict blocking is disabled.";
    dictionary["Plugins.Misc.HireManagement.Front.Title"] = "Hire availability";
    dictionary["Plugins.Misc.HireManagement.Front.Fields.ProductId"] = "Product ID";
    dictionary["Plugins.Misc.HireManagement.Front.Fields.Year"] = "Year";
    dictionary["Plugins.Misc.HireManagement.Front.Fields.Month"] = "Month";
    dictionary["Plugins.Misc.HireManagement.Front.Fields.DurationDays"] = "Hire duration (days)";
    dictionary["Plugins.Misc.HireManagement.Front.Actions.Load"] = "Load availability";
    dictionary["Plugins.Misc.HireManagement.Front.Messages.EnterProduct"] = "Enter a product ID to load availability.";
    dictionary["Plugins.Misc.HireManagement.Front.Messages.ProductNotFound"] = "Product not found or not published.";
    dictionary["Plugins.Misc.HireManagement.Front.Messages.CartConflict"] = "One or more rental items in your cart are no longer available for the selected dates. Please review your rental dates.";
    dictionary["Plugins.Misc.HireManagement.Front.Messages.PricingGuidance"] = "Duration options are read from the product's day-related attribute values as reference labels. The plugin ignores that attribute during add-to-cart to prevent additive 100%+ pricing behavior.";
    dictionary["Plugins.Misc.HireManagement.Front.Legend.Available"] = "Available";
    dictionary["Plugins.Misc.HireManagement.Front.Legend.LowAvailability"] = "Low availability";
    dictionary["Plugins.Misc.HireManagement.Front.Legend.FullyBooked"] = "Fully booked";
    dictionary["Plugins.Misc.HireManagement.Front.Legend.Unavailable"] = "Unavailable";
    int? nullable = new int?();
    await localizationService.AddOrUpdateLocaleResourceAsync((IDictionary<string, string>) dictionary, nullable);
    await this.EnsureRentalProductTemplateAsync();
    await base.InstallAsync();
  }

  public override async Task UninstallAsync()
  {
    foreach (ProductTemplate productTemplate in (await this._productTemplateService.GetAllProductTemplatesAsync()).Where<ProductTemplate>((Func<ProductTemplate, bool>) (template => template.ViewPath.Equals("/Plugins/Misc.HireManagement/Views/Public/ProductTemplate.Rental.cshtml", StringComparison.OrdinalIgnoreCase))).ToList<ProductTemplate>())
      await this._productTemplateService.DeleteProductTemplateAsync(productTemplate);
    await this._localizationService.DeleteLocaleResourcesAsync("Plugins.Misc.HireManagement", new int?());
    await base.UninstallAsync();
  }

  private async Task EnsureRentalProductTemplateAsync()
  {
    string ignoredProductTypes = 10.ToString((IFormatProvider) CultureInfo.InvariantCulture);
    ProductTemplate productTemplate1 = (await this._productTemplateService.GetAllProductTemplatesAsync()).FirstOrDefault<ProductTemplate>((Func<ProductTemplate, bool>) (productTemplate => productTemplate.ViewPath.Equals("/Plugins/Misc.HireManagement/Views/Public/ProductTemplate.Rental.cshtml", StringComparison.OrdinalIgnoreCase) || productTemplate.Name.Equals("Rental", StringComparison.OrdinalIgnoreCase)));
    if (productTemplate1 == null)
    {
      await this._productTemplateService.InsertProductTemplateAsync(new ProductTemplate()
      {
        Name = "Rental",
        ViewPath = "/Plugins/Misc.HireManagement/Views/Public/ProductTemplate.Rental.cshtml",
        DisplayOrder = 100,
        IgnoredProductTypes = ignoredProductTypes
      });
      ignoredProductTypes = (string) null;
    }
    else if (productTemplate1.Name.Equals("Rental", StringComparison.Ordinal) && productTemplate1.ViewPath.Equals("/Plugins/Misc.HireManagement/Views/Public/ProductTemplate.Rental.cshtml", StringComparison.Ordinal) && productTemplate1.IgnoredProductTypes.Equals(ignoredProductTypes, StringComparison.Ordinal))
    {
      ignoredProductTypes = (string) null;
    }
    else
    {
      productTemplate1.Name = "Rental";
      productTemplate1.ViewPath = "/Plugins/Misc.HireManagement/Views/Public/ProductTemplate.Rental.cshtml";
      productTemplate1.IgnoredProductTypes = ignoredProductTypes;
      if (productTemplate1.DisplayOrder <= 0)
        productTemplate1.DisplayOrder = 100;
      await this._productTemplateService.UpdateProductTemplateAsync(productTemplate1);
      ignoredProductTypes = (string) null;
    }
  }
}
