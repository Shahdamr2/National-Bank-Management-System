
using Microsoft.EntityFrameworkCore;
using NationalBank.Application.Interfaces;
using NationalBank.Domain.Entities;
using NationalBank.Domain.Enums;
using NationalBank.Infrastructure.Data;

namespace NationalBank.Infrastructure.Services
{
    public class AccountService : IAccountService
    {
        private readonly NationalBankContext _context;

        public AccountService(NationalBankContext context)
        {
            _context = context;
        }

        // Option 2: Open New Account
        public async Task OpenAccountForCustomerAsync(
            string accountNumber,
            AccountType accountType,
            string branchCode,
            int customerId,
            OwnershipType ownershipType)
        {
            var branch = await _context.Branches.FindAsync(branchCode);

            if (branch == null)
                throw new InvalidOperationException("Branch does not exist.");

            var customer = await _context.Customers.FindAsync(customerId);

            if (customer == null)
                throw new InvalidOperationException("Customer does not exist.");

            var accountExists = await _context.Accounts
                .AnyAsync(a => a.AccountNumber == accountNumber);

            if (accountExists)
                throw new InvalidOperationException("Account number already exists.");

            var account = new Account
            {
                AccountNumber = accountNumber,
                AccountType = accountType,
                BranchCode = branchCode,
                CurrentBalance = 0,
                OpeningDate = DateTime.Now
            };

            var customerAccount = new CustomerAccount
            {
                CustomerId = customerId,
                AccountNumber = accountNumber,
                OwnershipType = ownershipType,
                OwnershipStartDate = DateTime.Now,
                AccountStatus = AccountStatus.Active
            };

            await _context.Accounts.AddAsync(account);
            await _context.CustomerAccounts.AddAsync(customerAccount);

            await _context.SaveChangesAsync();
        }

        // Option 3: Update Account Status
        public async Task UpdateAccountStatusAsync(
            string accountNumber,
            int customerId,
            AccountStatus newStatus)
        {
            var customerAccount = await _context.CustomerAccounts
                .FindAsync(customerId, accountNumber);

            if (customerAccount == null)
                throw new InvalidOperationException(
                    "Customer account relationship does not exist.");

            customerAccount.AccountStatus = newStatus;

            await _context.SaveChangesAsync();
        }

        // Option 4: Remove Account from Customer
        public async Task RemoveAccountFromCustomerAsync(
            string accountNumber,
            int customerId)
        {
            var customerAccount = await _context.CustomerAccounts
                .FindAsync(customerId, accountNumber);

            if (customerAccount == null)
                throw new InvalidOperationException(
                    "Customer account relationship does not exist.");

            // Check if another customer owns this account
            bool hasOtherOwners = await _context.CustomerAccounts
                .AnyAsync(ca =>
                    ca.AccountNumber == accountNumber &&
                    ca.CustomerId != customerId);

            _context.CustomerAccounts.Remove(customerAccount);

            if (!hasOtherOwners)
            {
                var account = await _context.Accounts
                    .FindAsync(accountNumber);

                if (account != null)
                {
                    _context.Accounts.Remove(account);
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
