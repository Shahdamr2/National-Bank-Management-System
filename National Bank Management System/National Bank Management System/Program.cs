using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NationalBank.Application.Interfaces;
using NationalBank.Domain.Entities;
using NationalBank.Domain.Enums;
using NationalBank.Infrastructure.Data;
using NationalBank.Infrastructure.Services;

// Load configuration
var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

// Get connection string
var connectionString = configuration
    .GetConnectionString("DefaultConnection");

// Configure DbContext
var options = new DbContextOptionsBuilder<NationalBankContext>()
    .UseSqlServer(connectionString)
    .Options;

// Create DbContext
using var context = new NationalBankContext(options);

// Create Services
ICustomerService customerService = new CustomerService(context);
IAccountService accountService = new AccountService(context);

// Main Menu
bool exit = false;

while (!exit)
{
    Console.Clear();

    Console.WriteLine("==============================================");
    Console.WriteLine("          National Bank - Management");
    Console.WriteLine("==============================================");
    Console.WriteLine("  1) Add a new Customer");
    Console.WriteLine("  2) Open a new Account for a Customer");
    Console.WriteLine("  3) Update Account Status (Active / Closed)");
    Console.WriteLine("  4) Remove an Account from a Customer");
    Console.WriteLine("  5) List all Customers (with accounts)");
    Console.WriteLine("  0) Exit");
    Console.WriteLine("----------------------------------------------");
    Console.Write("Enter choice: ");

    string? choice = Console.ReadLine();

    try
    {
        switch (choice)
        {
            case "1":
                await AddCustomer();
                break;

            case "2":
                await OpenAccount();
                break;

            case "3":
                await UpdateAccountStatus();
                break;

            case "4":
                await RemoveAccount();
                break;

            case "5":
                await ListCustomers();
                break;

            case "0":
                exit = true;
                Console.WriteLine("Goodbye!");
                break;

            default:
                Console.WriteLine("Invalid choice. Please enter a valid option.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }

    if (!exit)
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to return to the menu...");
        Console.ReadKey(true);
    }
}


// ==========================================
// Option 1: Add a new Customer
// ==========================================
async Task AddCustomer()
{
    Console.Clear();
    Console.WriteLine("--- Add New Customer ---");

    var customer = new Customer
    {
        FullName = ReadRequired("Full Name        : "),
        NationalId = ReadRequired("National ID      : "),
        DateOfBirth = ReadDate("Date of Birth    (yyyy-MM-dd): "),
        Email = ReadRequired("Email            : "),
        PhoneNumber = ReadRequired("Phone            : "),
        Address = ReadRequired("Address          : "),
        CustomerType = ReadEnum<CustomerType>("Customer Type")
    };

    await customerService.AddCustomerAsync(customer);

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine();
    Console.WriteLine(
        $"Customer created successfully. CustomerId = {customer.Id}");
    Console.ResetColor();
}


// ==========================================
// Option 2: Open a new Account
// ==========================================
async Task OpenAccount()
{
    Console.Clear();
    Console.WriteLine("--- Open New Account ---");

    string accountNumber = ReadRequired("Account Number : ");

    AccountType accountType = ReadEnum<AccountType>("Account Type");

    string branchCode = ReadRequired("Branch Code    : ");

    int customerId = ReadInt("Customer Id    : ");

    OwnershipType ownershipType =
        ReadEnum<OwnershipType>("Ownership Role");

    Console.WriteLine();
    Console.WriteLine(
        $"Validating branch '{branchCode}' and customer #{customerId}...");

    await accountService.OpenAccountForCustomerAsync(
        accountNumber,
        accountType,
        branchCode,
        customerId,
        ownershipType);

    Console.ForegroundColor = ConsoleColor.Green;

    Console.WriteLine(
        $"Account '{accountNumber}' created and linked to customer " +
        $"{customerId} as {ownershipType} owner.");

    Console.ResetColor();
}


// ==========================================
// Option 3: Update Account Status
// ==========================================
async Task UpdateAccountStatus()
{
    Console.Clear();
    Console.WriteLine("--- Update Account Status ---");

    string accountNumber = ReadRequired("Account Number : ");

    int customerId = ReadInt("Customer Id     : ");

    AccountStatus newStatus =
        ReadEnum<AccountStatus>("New Status");

    await accountService.UpdateAccountStatusAsync(
        accountNumber,
        customerId,
        newStatus);

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"Status updated to {newStatus}.");
    Console.ResetColor();
}


// ==========================================
// Option 4: Remove an Account from a Customer
// ==========================================
async Task RemoveAccount()
{
    Console.Clear();
    Console.WriteLine("--- Remove Account From Customer ---");

    string accountNumber = ReadRequired("Account Number : ");

    int customerId = ReadInt("Customer Id     : ");

    // Check whether another customer owns this account
    bool hasOtherOwners = await context.CustomerAccounts
        .AnyAsync(ca =>
            ca.AccountNumber == accountNumber &&
            ca.CustomerId != customerId);

    await accountService.RemoveAccountFromCustomerAsync(
        accountNumber,
        customerId);

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine();
    Console.WriteLine("Ownership link deleted.");

    if (!hasOtherOwners)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(
            $"    That was the last owner — account '{accountNumber}' was also removed.");
    }

    Console.ResetColor();
}


// ==========================================
// Option 5: List all Customers with Accounts
// ==========================================
async Task ListCustomers()
{
    Console.Clear();
    Console.WriteLine("--- All Customers ---");
    Console.WriteLine();

    var customers =
        await customerService.GetAllCustomersWithAccountsAsync();

    if (!customers.Any())
    {
        Console.WriteLine("No customers found.");
        return;
    }

    foreach (var customer in customers)
    {
        Console.WriteLine(
            $"#{customer.Id} {customer.FullName} ({customer.CustomerType})");

        if (!customer.CustomerAccounts.Any())
        {
            Console.WriteLine("    (no accounts)");
        }
        else
        {
            foreach (var customerAccount in customer.CustomerAccounts)
            {
                var account = customerAccount.Account;

                if (account == null)
                    continue;

                string branchName =
                    account.Branch?.Name ?? account.BranchCode;

                Console.WriteLine(
                    $"    {account.AccountNumber,-12} " +
                    $"{account.AccountType,-10} " +
                    $"Balance: {account.CurrentBalance,12:N2}   " +
                    $"{customerAccount.OwnershipType,-8} " +
                    $"{customerAccount.AccountStatus,-7} " +
                    $"@ {branchName}");
            }
        }

        Console.WriteLine();
    }
}


// ==========================================
// Input Helper Methods
// ==========================================

string ReadRequired(string message)
{
    while (true)
    {
        Console.Write(message);

        string? input = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(input))
            return input.Trim();

        Console.WriteLine("This field is required. Please try again.");
    }
}

int ReadInt(string message)
{
    while (true)
    {
        Console.Write(message);

        if (int.TryParse(Console.ReadLine(), out int value))
            return value;

        Console.WriteLine("Invalid number. Please try again.");
    }
}

DateTime ReadDate(string message)
{
    while (true)
    {
        Console.Write(message);

        if (DateTime.TryParse(Console.ReadLine(), out DateTime date))
            return date;

        Console.WriteLine("Invalid date. Please enter a valid date.");
    }
}

T ReadEnum<T>(string title) where T : struct, Enum
{
    var values = Enum.GetValues<T>();

    while (true)
    {
        Console.WriteLine($"{title}:");

        for (int i = 0; i < values.Length; i++)
        {
            Console.WriteLine($"    {i + 1}) {values[i]}");
        }

        Console.Write("  Choice: ");

        if (int.TryParse(Console.ReadLine(), out int choice)
            && choice >= 1
            && choice <= values.Length)
        {
            return values[choice - 1];
        }

        Console.WriteLine("Invalid choice. Please try again.");
    }
}
