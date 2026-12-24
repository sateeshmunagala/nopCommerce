using LinqToDB;
using Nop.Data;
using Nop.Plugin.Misc.AIInterview.Domain;

namespace Nop.Plugin.Misc.AIInterview.Services;

internal static class CreditWalletAtomicOperations
{
    // ReadCommitted is enough: every balance change is one conditional UPDATE.
    // (TransactionScope defaults to Serializable, whose range locks deadlock staff sharing a wallet.)
    public static System.Transactions.TransactionScope CreateScope()
    {
        // join a surrounding transaction as-is (e.g. nopCommerce's serializable scopes); mixing isolation levels throws
        if (System.Transactions.Transaction.Current != null)
            return new System.Transactions.TransactionScope(
                System.Transactions.TransactionScopeOption.Required,
                System.Transactions.TransactionScopeAsyncFlowOption.Enabled);
        return new System.Transactions.TransactionScope(
            System.Transactions.TransactionScopeOption.Required,
            new System.Transactions.TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted },
            System.Transactions.TransactionScopeAsyncFlowOption.Enabled);
    }

    public static async Task<T> RetryOnDeadlockAsync<T>(Func<Task<T>> operation)
    {
        // a deadlock dooms a surrounding transaction, so only retry when this operation owns its transaction
        var canRetry = System.Transactions.Transaction.Current == null;
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                return await operation();
            }
            catch (Exception exception) when (canRetry && attempt < 3 && IsDeadlock(exception))
            {
                await Task.Delay(50 * attempt);
            }
        }
    }

    private static bool IsDeadlock(Exception exception)
    {
        for (var current = exception; current != null; current = current.InnerException)
            if (current.Message?.Contains("deadlock", StringComparison.OrdinalIgnoreCase) == true)
                return true;
        return false;
    }

    // adds a positive delta, or subtracts a negative one only while the balance covers it; false when nothing changed
    public static async Task<bool> TryAdjustBalanceAsync(IRepository<CreditWallet> walletRepository, int walletId, decimal delta)
    {
        var query = walletRepository.Table.Where(wallet => wallet.Id == walletId);
        if (delta < 0)
            query = query.Where(wallet => wallet.Balance >= -delta);
        var affectedRows = await query.Set(wallet => wallet.Balance, wallet => wallet.Balance + delta).UpdateAsync();
        return affectedRows > 0;
    }

    // zeroes a balance only if it still equals the expected amount (only one concurrent caller can take it)
    public static async Task<bool> TryTakeBalanceAsync(IRepository<CreditWallet> walletRepository, int walletId, decimal expectedBalance)
    {
        var affectedRows = await walletRepository.Table
            .Where(wallet => wallet.Id == walletId && wallet.Balance == expectedBalance)
            .Set(wallet => wallet.Balance, 0m)
            .UpdateAsync();
        return affectedRows > 0;
    }

    public static async Task<int> DeleteIfEmptyAsync(IRepository<CreditWallet> walletRepository, int walletId)
    {
        return await walletRepository.Table.Where(wallet => wallet.Id == walletId && wallet.Balance == 0).DeleteAsync();
    }

    public static async Task<int> MoveLedgerEntriesAsync(IRepository<CreditLedgerEntry> ledgerRepository, int fromWalletId, int toWalletId, int? performedByCustomerId)
    {
        var query = ledgerRepository.Table.Where(entry => entry.CreditWalletId == fromWalletId);
        if (performedByCustomerId > 0)
        {
            return await query
                .Set(entry => entry.CreditWalletId, toWalletId)
                .Set(entry => entry.PerformedByCustomerId, entry => entry.PerformedByCustomerId ?? performedByCustomerId)
                .UpdateAsync();
        }
        return await query.Set(entry => entry.CreditWalletId, toWalletId).UpdateAsync();
    }
}
