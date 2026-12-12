using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using NationalBank.Domain.Entities;

namespace NationalBank.Infrastructure.Data
{
    public class NationalBankContext : DbContext
    {
        public NationalBankContext(DbContextOptions<NationalBankContext> options) : base(options)
        {

        }
        // DbSets
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<CustomerAccount> CustomerAccounts { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(NationalBankContext).Assembly);
        }




    }
}
