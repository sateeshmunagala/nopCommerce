using FluentMigrator;
using Nop.Data.Migrations;
using Nop.Plugin.Misc.AIInterview.Domain;

namespace Nop.Plugin.Misc.AIInterview.Data;

[NopMigration("2026/12/24 12:00:00", "Misc.AIInterview organisation wallets and ledger audit", MigrationProcessType.Update)]
public class OrganizationWalletMigration : Migration
{
    private const string WalletTable = nameof(CreditWallet);
    private const string LedgerTable = nameof(CreditLedgerEntry);
    private const string WalletVendorIndex = "IX_AIInterview_CreditWallet_VendorId";
    private const string LedgerWalletIndex = "IX_AIInterview_CreditLedgerEntry_CreditWalletId";

    public override void Up()
    {
        if (!Schema.Table(WalletTable).Column(nameof(CreditWallet.VendorId)).Exists())
            Alter.Table(WalletTable).AddColumn(nameof(CreditWallet.VendorId)).AsInt32().NotNullable().WithDefaultValue(0);
        if (!Schema.Table(WalletTable).Index(WalletVendorIndex).Exists())
            Create.Index(WalletVendorIndex).OnTable(WalletTable).OnColumn(nameof(CreditWallet.VendorId)).Ascending();
        if (!Schema.Table(LedgerTable).Column(nameof(CreditLedgerEntry.PerformedByCustomerId)).Exists())
            Alter.Table(LedgerTable).AddColumn(nameof(CreditLedgerEntry.PerformedByCustomerId)).AsInt32().Nullable();
        if (!Schema.Table(LedgerTable).Column(nameof(CreditLedgerEntry.RelatedWalletId)).Exists())
            Alter.Table(LedgerTable).AddColumn(nameof(CreditLedgerEntry.RelatedWalletId)).AsInt32().Nullable();
        if (!Schema.Table(LedgerTable).Index(LedgerWalletIndex).Exists())
            Create.Index(LedgerWalletIndex).OnTable(LedgerTable).OnColumn(nameof(CreditLedgerEntry.CreditWalletId)).Ascending();
    }

    public override void Down()
    {
        if (Schema.Table(LedgerTable).Index(LedgerWalletIndex).Exists())
            Delete.Index(LedgerWalletIndex).OnTable(LedgerTable);
        if (Schema.Table(WalletTable).Index(WalletVendorIndex).Exists())
            Delete.Index(WalletVendorIndex).OnTable(WalletTable);
        if (Schema.Table(WalletTable).Column(nameof(CreditWallet.VendorId)).Exists())
            Delete.Column(nameof(CreditWallet.VendorId)).FromTable(WalletTable);
        if (Schema.Table(LedgerTable).Column(nameof(CreditLedgerEntry.PerformedByCustomerId)).Exists())
            Delete.Column(nameof(CreditLedgerEntry.PerformedByCustomerId)).FromTable(LedgerTable);
        if (Schema.Table(LedgerTable).Column(nameof(CreditLedgerEntry.RelatedWalletId)).Exists())
            Delete.Column(nameof(CreditLedgerEntry.RelatedWalletId)).FromTable(LedgerTable);
    }
}
