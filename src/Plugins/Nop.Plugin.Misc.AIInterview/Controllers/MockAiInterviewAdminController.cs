using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Core;
using Nop.Plugin.Misc.AIInterview;
using Nop.Plugin.Misc.AIInterview.Models;
using Nop.Plugin.Misc.AIInterview.Services;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Stores;
using Nop.Services.Vendors;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Misc.AIInterview.Controllers;

[Area(AreaNames.ADMIN)]
[AuthorizeAdmin]
[AutoValidateAntiforgeryToken]
public class MockAiInterviewAdminController : BasePluginController
{
    private readonly ICreditService _creditService;
    private readonly ISponsorInviteService _inviteService;
    private readonly ILocalizationService _localizationService;
    private readonly INotificationService _notificationService;
    private readonly IWorkContext _workContext;
    private readonly ISettingService _settingService;
    private readonly AIInterviewSettings _aiInterviewSettings;
    private readonly MockAIInterviewSettings _mockAIInterviewSettings;
    private readonly IInstituteStoreService _instituteStoreService;
    private readonly IStoreService _storeService;
    private readonly IVendorService _vendorService;

    public MockAiInterviewAdminController(ICreditService creditService,
        ISponsorInviteService inviteService,
        ILocalizationService localizationService,
        INotificationService notificationService,
        IWorkContext workContext,
        ISettingService settingService,
        AIInterviewSettings aiInterviewSettings,
        MockAIInterviewSettings mockAIInterviewSettings,
        IInstituteStoreService instituteStoreService,
        IStoreService storeService,
        IVendorService vendorService)
    {
        _creditService = creditService;
        _inviteService = inviteService;
        _localizationService = localizationService;
        _notificationService = notificationService;
        _workContext = workContext;
        _settingService = settingService;
        _aiInterviewSettings = aiInterviewSettings;
        _mockAIInterviewSettings = mockAIInterviewSettings;
        _instituteStoreService = instituteStoreService;
        _storeService = storeService;
        _vendorService = vendorService;
    }

    protected async Task<string> GetLocalizedTextAsync(string resourceKey, string defaultValue)
    {
        var text = await _localizationService.GetResourceAsync(resourceKey);
        return string.IsNullOrWhiteSpace(text) || string.Equals(text, resourceKey, StringComparison.OrdinalIgnoreCase)
            ? defaultValue
            : text;
    }

    protected async Task<IActionResult> LocalizedErrorAsync(string resourceKey, string defaultValue, int statusCode = 400)
    {
        var text = await GetLocalizedTextAsync(resourceKey, defaultValue);
        return new JsonResult(new { success = false, message = text, error = text })
        {
            StatusCode = statusCode
        };
    }

    protected static int NormalizeMockInterviewQuestionCount(int questionCount)
    {
        return Math.Clamp(questionCount <= 0 ? 5 : questionCount, 1, 10);
    }

    protected async Task<AIInterviewConfigureModel> PrepareConfigureModelAsync(AIInterviewConfigureModel model = null)
    {
        model ??= new AIInterviewConfigureModel
        {
            Enabled = _aiInterviewSettings.Enabled,
            MockInterviewQuestionCount = NormalizeMockInterviewQuestionCount(_aiInterviewSettings.MockInterviewQuestionCount)
        };

        var mappings = await _instituteStoreService.GetStoreInstituteMappingsAsync();
        model.InstituteStores = (await _storeService.GetAllStoresAsync()).Select(store => new InstituteStoreMappingModel
        {
            StoreId = store.Id,
            StoreName = store.Name,
            StoreUrl = store.Url,
            InstituteVendorId = mappings.TryGetValue(store.Id, out var vendorId) ? vendorId : 0
        }).ToList();
        model.AvailableInstituteVendors = new List<SelectListItem> { new("Public store (no institute)", "0") };
        foreach (var vendor in await _vendorService.GetAllVendorsAsync(showHidden: true))
            model.AvailableInstituteVendors.Add(new SelectListItem($"{vendor.Name} (vendor #{vendor.Id}){(vendor.Active ? string.Empty : " - inactive")}", vendor.Id.ToString()));

        return model;
    }

    protected async Task<bool> SaveInstituteStoreMappingsAsync(AIInterviewConfigureModel model)
    {
        var rows = model.InstituteStores.Where(row => row.StoreId > 0).ToList();
        if (rows.Where(row => row.InstituteVendorId > 0).GroupBy(row => row.InstituteVendorId).Any(group => group.Count() > 1))
        {
            _notificationService.ErrorNotification("An institute can be mapped to only one store.");
            return false;
        }

        foreach (var row in rows)
            await _instituteStoreService.SetInstituteVendorIdForStoreAsync(row.StoreId, 0);
        foreach (var row in rows.Where(row => row.InstituteVendorId > 0))
            await _instituteStoreService.SetInstituteVendorIdForStoreAsync(row.StoreId, row.InstituteVendorId);

        return true;
    }

    public async Task<IActionResult> Configure()
    {
        return View("~/Plugins/Misc.AIInterview/Views/MockAiInterviewAdmin/Configure.cshtml", await PrepareConfigureModelAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Configure(AIInterviewConfigureModel model)
    {
        if (!ModelState.IsValid)
            return View("~/Plugins/Misc.AIInterview/Views/MockAiInterviewAdmin/Configure.cshtml", await PrepareConfigureModelAsync(model));

        var settings = await _settingService.LoadSettingAsync<AIInterviewSettings>() ?? _aiInterviewSettings;
        settings.Enabled = model.Enabled;
        await _settingService.SaveSettingAsync(settings, x => x.Enabled, 0, false);
        await _settingService.ClearCacheAsync();

        if (await SaveInstituteStoreMappingsAsync(model))
            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));

        return RedirectToRoute(AIInterviewDefaults.ConfigurationRouteName);
    }

    public async Task<IActionResult> MockConfigure()
    {
        return View("~/Plugins/Misc.AIInterview/Views/MockAiInterviewAdmin/Configure.cshtml", await PrepareConfigureModelAsync());
    }

    [HttpPost]
    public async Task<IActionResult> MockConfigure(AIInterviewConfigureModel model)
    {
        if (!ModelState.IsValid)
            return View("~/Plugins/Misc.AIInterview/Views/MockAiInterviewAdmin/Configure.cshtml", await PrepareConfigureModelAsync(model));

        var settings = await _settingService.LoadSettingAsync<AIInterviewSettings>() ?? _aiInterviewSettings;
        settings.Enabled = model.Enabled;
        await _settingService.SaveSettingAsync(settings, x => x.Enabled, 0, false);
        await _settingService.ClearCacheAsync();

        if (await SaveInstituteStoreMappingsAsync(model))
            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));

        return RedirectToRoute(AIInterviewDefaults.AdminMockConfigureRouteName);
    }

    [HttpPost]
    public async Task<IActionResult> TopUpCredits(int customerId, decimal amount)
    {
        if (amount <= 0)
        {
            return await LocalizedErrorAsync("Plugins.Misc.AIInterview.Admin.TopUp.InvalidAmount", "Invalid top-up amount.");
        }

        await _creditService.AddCreditAsync(customerId, amount, await _localizationService.GetResourceAsync("Plugins.Misc.AIInterview.Admin.TopUp.Remarks"));

        return Json(new { success = true, message = await _localizationService.GetResourceAsync("Plugins.Misc.AIInterview.Admin.TopUp.Success") });
    }

    [HttpPost]
    public async Task<IActionResult> CreateSponsorInvite(string email, int productId, int maxAttempts, DateTime? expiryDateUtc, int? sponsorId)
    {
        try
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var effectiveSponsorId = sponsorId ?? customer.Id;
            await _inviteService.CreateInviteAsync(effectiveSponsorId, email, productId, maxAttempts, expiryDateUtc);

            return Json(new { success = true, message = await _localizationService.GetResourceAsync("Plugins.Misc.AIInterview.Admin.Invite.Success") });
        }
        catch (NopException ex)
        {
            return Json(new { error = ex.Message });
        }
        catch (Exception)
        {
            return await LocalizedErrorAsync("Plugins.Misc.AIInterview.Admin.Invite.UnexpectedError", "An unexpected error occurred.");
        }
    }
}
