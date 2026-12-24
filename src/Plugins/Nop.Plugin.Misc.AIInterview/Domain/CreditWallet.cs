using Nop.Core;

namespace Nop.Plugin.Misc.AIInterview.Domain;

public class CreditWallet : BaseEntity
{
    /// <summary>
    /// Gets or sets the owner of a personal wallet, or 0 for an organisation wallet
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// Gets or sets the owner of an organisation wallet shared by its staff, or 0 for a personal wallet
    /// </summary>
    public int VendorId { get; set; }
    public decimal Balance { get; set; }
}
