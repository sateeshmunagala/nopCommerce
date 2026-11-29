// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.Services.HireShoppingCartService
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Nop.Core;
using Nop.Core.Caching;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Discounts;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Stores;
using Nop.Core.Events;
using Nop.Data;
using Nop.Services.Attributes;
using Nop.Services.Catalog;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Orders;
using Nop.Services.Security;
using Nop.Services.Seo;
using Nop.Services.Shipping;
using Nop.Services.Shipping.Date;
using Nop.Services.Stores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

#nullable enable
namespace Nop.Plugin.Misc.HireManagement.Services;

public class HireShoppingCartService : ShoppingCartService
{
  private readonly 
  #nullable disable
  IHireBookingService _hireBookingService;

  public HireShoppingCartService(
    CatalogSettings catalogSettings,
    IAclService aclService,
    IAttributeParser<CheckoutAttribute, CheckoutAttributeValue> checkoutAttributeParser,
    IAttributeService<CheckoutAttribute, CheckoutAttributeValue> checkoutAttributeService,
    ICurrencyService currencyService,
    ICustomerService customerService,
    IDateRangeService dateRangeService,
    IDateTimeHelper dateTimeHelper,
    IEventPublisher eventPublisher,
    IGenericAttributeService genericAttributeService,
    IGiftCardService giftCardService,
    IHttpContextAccessor httpContextAccessor,
    ILocalizationService localizationService,
    IPermissionService permissionService,
    IPriceCalculationService priceCalculationService,
    IPriceFormatter priceFormatter,
    IProductAttributeParser productAttributeParser,
    IProductAttributeService productAttributeService,
    IProductService productService,
    IRepository<ShoppingCartItem> sciRepository,
    IShippingService shippingService,
    IShortTermCacheManager shortTermCacheManager,
    IStaticCacheManager staticCacheManager,
    IStoreContext storeContext,
    IStoreService storeService,
    IStoreMappingService storeMappingService,
    IUrlRecordService urlRecordService,
    IWorkContext workContext,
    LinkGenerator linkGenerator,
    OrderSettings orderSettings,
    ShoppingCartSettings shoppingCartSettings,
    IHireBookingService hireBookingService)
    : base(catalogSettings, aclService, checkoutAttributeParser, checkoutAttributeService, currencyService, customerService, dateRangeService, dateTimeHelper, eventPublisher, genericAttributeService, giftCardService, httpContextAccessor, localizationService, permissionService, priceCalculationService, priceFormatter, productAttributeParser, productAttributeService, productService, sciRepository, shippingService, shortTermCacheManager, staticCacheManager, storeContext, storeService, storeMappingService, urlRecordService, workContext, linkGenerator, orderSettings, shoppingCartSettings)
  {
    this._hireBookingService = hireBookingService;
  }

  public override async Task<IList<string>> GetShoppingCartItemWarningsAsync(
    Customer customer,
    ShoppingCartType shoppingCartType,
    Product product,
    int storeId,
    string attributesXml,
    Decimal customerEnteredPrice,
    DateTime? rentalStartDate = null,
    DateTime? rentalEndDate = null,
    int quantity = 1,
    bool addRequiredProducts = true,
    int shoppingCartItemId = 0,
    bool getStandardWarnings = true,
    bool getAttributesWarnings = true,
    bool getGiftCardWarnings = true,
    bool getRequiredProductWarnings = true,
    bool getRentalWarnings = true)
  {
    IList<string> warnings = await base.GetShoppingCartItemWarningsAsync(customer, shoppingCartType, product, storeId, attributesXml, customerEnteredPrice, rentalStartDate, rentalEndDate, quantity, addRequiredProducts, shoppingCartItemId, getStandardWarnings, getAttributesWarnings, getGiftCardWarnings, getRequiredProductWarnings, getRentalWarnings);
    if (warnings.Any<string>() || !product.IsRental || shoppingCartType != ShoppingCartType.ShoppingCart || !rentalStartDate.HasValue || !rentalEndDate.HasValue)
      return warnings;
    int normalizedQuantity = quantity < 1 ? 1 : quantity;
    IList<string> stringList;
    if (!await this._hireBookingService.IsSelectionAvailableAsync(((BaseEntity) product).Id, rentalStartDate.Value, rentalEndDate.Value, normalizedQuantity))
    {
      stringList = warnings;
      stringList.Add(await this._localizationService.GetResourceAsync("Plugins.Misc.HireManagement.Front.Messages.CartConflict"));
      stringList = (IList<string>) null;
    }
    if (warnings.Any<string>())
      return warnings;
    IList<ShoppingCartItem> shoppingCartAsync = await this.GetShoppingCartAsync(customer, ShoppingCartType.ShoppingCart, storeId, new int?(((BaseEntity) product).Id), new DateTime?(), new DateTime?(), new int?());
    int num1 = 0;
    foreach (ShoppingCartItem shoppingCartItem in (IEnumerable<ShoppingCartItem>) shoppingCartAsync)
    {
      if (shoppingCartItemId <= 0 || ((BaseEntity) shoppingCartItem).Id != shoppingCartItemId)
      {
        DateTime? nullable = shoppingCartItem.RentalStartDateUtc;
        if (nullable.HasValue)
        {
          nullable = shoppingCartItem.RentalEndDateUtc;
          if (nullable.HasValue)
          {
            DateTime aStart = rentalStartDate.Value;
            DateTime aEnd = rentalEndDate.Value;
            nullable = shoppingCartItem.RentalStartDateUtc;
            DateTime bStart = nullable.Value;
            nullable = shoppingCartItem.RentalEndDateUtc;
            DateTime bEnd = nullable.Value;
            if (HireShoppingCartService.Intersects(aStart, aEnd, bStart, bEnd))
              num1 += Math.Max(shoppingCartItem.Quantity, 1);
          }
        }
      }
    }
    int num2 = Math.Max(product.StockQuantity, 1);
    if (num1 + normalizedQuantity > num2)
    {
      stringList = warnings;
      stringList.Add(await this._localizationService.GetResourceAsync("Plugins.Misc.HireManagement.Front.Messages.CartConflict"));
      stringList = (IList<string>) null;
    }
    return warnings;
  }

  public override async Task<(Decimal unitPrice, Decimal discountAmount, List<Discount> appliedDiscounts)> GetUnitPriceAsync(
    Product product,
    Customer customer,
    Store store,
    ShoppingCartType shoppingCartType,
    int quantity,
    string attributesXml,
    Decimal customerEnteredPrice,
    DateTime? rentalStartDate,
    DateTime? rentalEndDate,
    bool includeDiscounts)
  {
    Product product1 = product;
    if ((product1 != null ? (product1.IsRental ? 1 : 0) : 0) != 0 && rentalStartDate.HasValue && rentalEndDate.HasValue && !string.IsNullOrEmpty(attributesXml))
    {
      int? durationDaysAsync = await this.GetSelectedDurationDaysAsync(attributesXml);
      if (durationDaysAsync.HasValue && durationDaysAsync.Value > 0)
        rentalEndDate = new DateTime?(rentalStartDate.Value.AddDays(durationDaysAsync.Value > 7 ? 7.0 : (double) durationDaysAsync.Value));
    }
    return await base.GetUnitPriceAsync(product, customer, store, shoppingCartType, quantity, attributesXml, customerEnteredPrice, rentalStartDate, rentalEndDate, includeDiscounts);
  }

  private async Task<int?> GetSelectedDurationDaysAsync(string attributesXml)
  {
    IList<ProductAttributeValue> attributeValuesAsync = await this._productAttributeParser.ParseProductAttributeValuesAsync(attributesXml, 0);
    if (attributeValuesAsync == null || attributeValuesAsync.Count == 0)
      return new int?();
    foreach (ProductAttributeValue productAttributeValue in (IEnumerable<ProductAttributeValue>) attributeValuesAsync)
    {
      if (!string.IsNullOrWhiteSpace(productAttributeValue?.Name))
      {
        Match match = Regex.Match(productAttributeValue.Name, "(\\d+)\\s*day", RegexOptions.IgnoreCase);
        int result;
        if (match.Success && int.TryParse(match.Groups[1].Value, out result) && result > 0)
          return new int?(result);
      }
    }
    return new int?();
  }

  private static bool Intersects(DateTime aStart, DateTime aEnd, DateTime bStart, DateTime bEnd)
  {
    return aStart <= bEnd && bStart <= aEnd;
  }

  public override async Task<IList<string>> GetShoppingCartWarningsAsync(
    IList<ShoppingCartItem> shoppingCart,
    string checkoutAttributesXml,
    bool validateCheckoutAttributes)
  {
    IList<string> warnings = await base.GetShoppingCartWarningsAsync(shoppingCart, checkoutAttributesXml, validateCheckoutAttributes);
    foreach (ShoppingCartItem shoppingCartItem in (IEnumerable<ShoppingCartItem>) shoppingCart)
    {
      ShoppingCartItem item = shoppingCartItem;
      Product productByIdAsync = await this._productService.GetProductByIdAsync(item.ProductId);
      if (productByIdAsync != null && productByIdAsync.IsRental && item.RentalStartDateUtc.HasValue && item.RentalEndDateUtc.HasValue)
      {
        int requestedQuantity = item.Quantity < 1 ? 1 : item.Quantity;
        if (!await this._hireBookingService.IsSelectionAvailableAsync(((BaseEntity) productByIdAsync).Id, item.RentalStartDateUtc.Value, item.RentalEndDateUtc.Value, requestedQuantity))
        {
          string resourceAsync = await this._localizationService.GetResourceAsync("Plugins.Misc.HireManagement.Front.Messages.CartConflict");
          if (!warnings.Contains(resourceAsync))
            warnings.Add(resourceAsync);
        }
        item = (ShoppingCartItem) null;
      }
    }
    IList<string> cartWarningsAsync = warnings;
    warnings = (IList<string>) null;
    return cartWarningsAsync;
  }
}
