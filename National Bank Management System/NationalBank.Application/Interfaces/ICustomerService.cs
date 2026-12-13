using System;
using System.Collections.Generic;
using System.Text;
using NationalBank.Domain.Entities;


namespace NationalBank.Application.Interfaces
{
    public interface ICustomerService
    {
        Task AddCustomerAsync(Customer customer);
        Task<IEnumerable<Customer>> GetAllCustomersWithAccountsAsync();

    }
}
