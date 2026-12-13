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

        public async Task OpenAccountForCustomerAsync(
            string accountNumber,
            AccountType accountType,
            string branchCode,
            int customerId,
            OwnershipType ownershipType)
        {
            // Check if branch exists
            var branch = await _context.Branches.FindAsync(branchCode);

            if (branch == null)
                throw new InvalidOperationException("Branch does not exist.");

            // Check if customer exists
            var customer = await _context.Customers.FindAsync(customerId);

            if (customer == null)
                throw new InvalidOperationException("Customer does not exist.");

            // Check if account number already exists
            var accountExists = await _context.Accounts
                .AnyAsync(a => a.AccountNumber == accountNumber);

            if (accountExists)
                throw new InvalidOperationException("Account number already exists.");

            // Create Account
            var account = new Account
            {
                AccountNumber = accountNumber,
                AccountType = accountType,
                BranchCode = branchCode,
                CurrentBalance = 0,
                OpeningDate = DateTime.Now
            };

            // Create CustomerAccount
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
        public async Task UpdateAccountStatusAsync(string accountNumber, int customerId)
        {
            var customerAccount = await _context.CustomerAccounts
                .FindAsync(customerId, accountNumber);

            if (customerAccount == null)
                throw new InvalidOperationException(
                    "Customer account relationship does not exist.");

            customerAccount.AccountStatus =
                customerAccount.AccountStatus == AccountStatus.Active
                    ? AccountStatus.Closed
                    : AccountStatus.Active;

            await _context.SaveChangesAsync();
        }
        public async Task RemoveAccountFromCustomerAsync(string accountNumber, int customerId)
        {
            var customerAccount = await _context.CustomerAccounts
                .FindAsync(customerId, accountNumber);

            if (customerAccount == null)
                throw new InvalidOperationException(
                    "Customer account relationship does not exist.");

            _context.CustomerAccounts.Remove(customerAccount);

            await _context.SaveChangesAsync();
        }
    }
}