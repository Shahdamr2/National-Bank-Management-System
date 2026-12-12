using System;
using System.Collections.Generic;
using System.Text;
using NationalBank.Domain.Enums;

namespace NationalBank.Domain.Entities
{
    public class Account
    {
        public string AccountNumber { get; set; }
        public decimal CurrentBalance { get; set; }
        public AccountType AccountType { get; set; }

        public DateTime OpeningDate { get; set; }
        //Relationship with Branch

        public string BranchCode { get; set; }
        public Branch Branch { get; set; }

        //Relationship with CustomerAccount
        public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();

        //Relationship with Transaction
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
