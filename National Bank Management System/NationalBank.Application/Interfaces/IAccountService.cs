
using NationalBank.Domain.Enums;

namespace NationalBank.Application.Interfaces
{
    public interface IAccountService
    {
        Task OpenAccountForCustomerAsync(
            string accountNumber,
            AccountType accountType,
            string branchCode,
            int customerId,
            OwnershipType ownershipType);

        Task UpdateAccountStatusAsync(
            string accountNumber,
            int customerId,
            AccountStatus newStatus);

        Task RemoveAccountFromCustomerAsync(
            string accountNumber,
            int customerId);
    }
}
