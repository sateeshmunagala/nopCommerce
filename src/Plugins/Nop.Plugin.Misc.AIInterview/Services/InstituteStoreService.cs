using Nop.Core;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Stores;
using Nop.Data;
using Nop.Services.Configuration;
using Nop.Services.Helpers;
using Nop.Services.Stores;

namespace Nop.Plugin.Misc.AIInterview.Services;

public interface IInstituteStoreService
{
    Task<int> GetInstituteVendorIdForStoreAsync(int storeId);
    Task<IDictionary<int, int>> GetStoreInstituteMappingsAsync();
    Task<Store> GetStoreForInstituteVendorAsync(int vendorId);
    Task SetInstituteVendorIdForStoreAsync(int storeId, int vendorId);
    Task<int> GetStudentInstituteVendorIdAsync(int customerId);
    Task<Store> GetInstituteHomeStoreAsync(Customer customer);
    Task<(Store Store, string StoreLocation)> GetNotificationStoreAsync(Customer customer);
}

public class InstituteStoreService : IInstituteStoreService
{
    private readonly ISettingService _settingService;
    private readonly IStoreService _storeService;
    private readonly IRepository<GenericAttribute> _genericAttributeRepository;
    private readonly IStoreContext _storeContext;
    private readonly IWebHelper _webHelper;

    public InstituteStoreService(ISettingService settingService, IStoreService storeService,
        IRepository<GenericAttribute> genericAttributeRepository, IStoreContext storeContext, IWebHelper webHelper)
    {
        _settingService = settingService;
        _storeService = storeService;
        _genericAttributeRepository = genericAttributeRepository;
        _storeContext = storeContext;
        _webHelper = webHelper;
    }

    public virtual async Task<int> GetInstituteVendorIdForStoreAsync(int storeId)
    {
        if (storeId <= 0)
            return 0;

        var vendorId = await _settingService.GetSettingByKeyAsync(AIInterviewDefaults.StoreInstituteVendorIdSettingKey, 0, storeId, loadSharedValueIfNotFound: false);
        return Math.Max(0, vendorId);
    }

    public virtual async Task<IDictionary<int, int>> GetStoreInstituteMappingsAsync()
    {
        var mappings = new Dictionary<int, int>();
        foreach (var store in await _storeService.GetAllStoresAsync())
        {
            var vendorId = await GetInstituteVendorIdForStoreAsync(store.Id);
            if (vendorId > 0)
                mappings[store.Id] = vendorId;
        }

        return mappings;
    }

    public virtual async Task<Store> GetStoreForInstituteVendorAsync(int vendorId)
    {
        if (vendorId <= 0)
            return null;

        var mappings = await GetStoreInstituteMappingsAsync();
        var storeId = mappings.Where(mapping => mapping.Value == vendorId).Select(mapping => mapping.Key).DefaultIfEmpty().Min();
        return storeId > 0 ? await _storeService.GetStoreByIdAsync(storeId) : null;
    }

    public virtual async Task SetInstituteVendorIdForStoreAsync(int storeId, int vendorId)
    {
        if (storeId <= 0)
            throw new ArgumentOutOfRangeException(nameof(storeId));

        if (vendorId > 0)
        {
            var mappings = await GetStoreInstituteMappingsAsync();
            if (mappings.Any(mapping => mapping.Key != storeId && mapping.Value == vendorId))
                throw new InvalidOperationException("An institute can be mapped to only one store.");

            await _settingService.SetSettingAsync(AIInterviewDefaults.StoreInstituteVendorIdSettingKey, vendorId, storeId, false);
        }
        else
        {
            var setting = await _settingService.GetSettingAsync(AIInterviewDefaults.StoreInstituteVendorIdSettingKey, storeId);
            if (setting != null)
                await _settingService.DeleteSettingAsync(setting);
        }

        await _settingService.ClearCacheAsync();
    }

    public virtual Task<int> GetStudentInstituteVendorIdAsync(int customerId)
    {
        var value = _genericAttributeRepository.Table
            .Where(attribute => attribute.KeyGroup == nameof(Customer) &&
                attribute.Key == AIInterviewDefaults.InstituteVendorIdAttributeKey && attribute.EntityId == customerId)
            .Select(attribute => attribute.Value)
            .FirstOrDefault();
        return Task.FromResult(int.TryParse(value, out var vendorId) ? vendorId : 0);
    }

    public virtual async Task<Store> GetInstituteHomeStoreAsync(Customer customer)
    {
        if (customer == null)
            return null;

        var vendorId = await GetStudentInstituteVendorIdAsync(customer.Id);
        if (vendorId == 0)
            vendorId = customer.VendorId;

        return await GetStoreForInstituteVendorAsync(vendorId);
    }

    public virtual async Task<(Store Store, string StoreLocation)> GetNotificationStoreAsync(Customer customer)
    {
        var homeStore = await GetInstituteHomeStoreAsync(customer);
        if (!string.IsNullOrWhiteSpace(homeStore?.Url))
            return (homeStore, homeStore.Url.TrimEnd('/'));

        return (await _storeContext.GetCurrentStoreAsync(), _webHelper.GetStoreLocation().TrimEnd('/'));
    }
}
