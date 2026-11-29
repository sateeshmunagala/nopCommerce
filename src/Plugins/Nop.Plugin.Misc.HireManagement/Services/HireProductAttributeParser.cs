// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.Services.HireProductAttributeParser
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

using Microsoft.AspNetCore.Http;
using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Data;
using Nop.Services.Catalog;
using Nop.Services.Directory;
using Nop.Services.Localization;
using Nop.Services.Media;
using System;
using System.Globalization;

#nullable disable
namespace Nop.Plugin.Misc.HireManagement.Services;

public class HireProductAttributeParser(
  ICurrencyService currencyService,
  IDownloadService downloadService,
  ILocalizationService localizationService,
  IProductAttributeService productAttributeService,
  IRepository<ProductAttributeValue> productAttributeValueRepository,
  IWorkContext workContext) : ProductAttributeParser(currencyService, downloadService, localizationService, productAttributeService, productAttributeValueRepository, workContext)
{
  public override void ParseRentalDates(
    Product product,
    IFormCollection form,
    out DateTime? startDate,
    out DateTime? endDate)
  {
    startDate = new DateTime?();
    endDate = new DateTime?();
    if (!product.IsRental)
      return;
    string str1 = form[$"rental_start_datetime_{((BaseEntity) product).Id}"].ToString();
    string str2 = form[$"rental_end_datetime_{((BaseEntity) product).Id}"].ToString();
    DateTime parsedDate;
    if (HireProductAttributeParser.TryParseDateTime(str1, out parsedDate))
      startDate = new DateTime?(DateTime.SpecifyKind(parsedDate, DateTimeKind.Unspecified));
    if (HireProductAttributeParser.TryParseDateTime(str2, out DateTime parsedEndDate))
      endDate = new DateTime?(DateTime.SpecifyKind(parsedEndDate, DateTimeKind.Unspecified));
    if (startDate.HasValue && endDate.HasValue)
      return;
    base.ParseRentalDates(product, form, out DateTime? fallbackStartDate, out DateTime? fallbackEndDate);
    startDate ??= fallbackStartDate;
    endDate ??= fallbackEndDate;
  }

  private static bool TryParseDateTime(string value, out DateTime parsedDate)
  {
    return DateTime.TryParseExact(value, new string[2]
    {
      "yyyy-MM-ddTHH:mm",
      "yyyy-MM-ddTHH:mm:ss"
    }, (IFormatProvider) CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate) || DateTime.TryParse(value, (IFormatProvider) CultureInfo.CurrentCulture, DateTimeStyles.None, out parsedDate) || DateTime.TryParse(value, (IFormatProvider) CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate);
  }
}
