using Microsoft.EntityFrameworkCore;
using NationalBank.Application.Interfaces;
using NationalBank.Domain.Entities;
using NationalBank.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace NationalBank.Infrastructure.Services
{

    public class CustomerService : ICustomerService
    {
        private readonly NationalBankContext _context;

        public CustomerService(NationalBankContext context)
        {
            _context = context;
        }

        public async Task AddCustomerAsync(Customer customer)
        {
            await _context.Customers.AddAsync(customer);
            await _context.SaveChangesAsync();
        }

        public async Task<Customer?> GetCustomerByIdAsync(int id)
        {
            return await _context.Customers.FindAsync(id);
        }

        public async Task<IEnumerable<Customer>> GetAllCustomersWithAccountsAsync()
        {
            return await _context.Customers
                .Include(c => c.CustomerAccounts)
                .ThenInclude(ca => ca.Account)
                .ToListAsync();
        }


    }
}
