using System;
using System.Collections.Generic;
using System.Text;
using NationalBank.Domain.Enums;

namespace NationalBank.Domain.Entities
{
    public class Transaction
    {
        public int TransactionNumber { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Note { get; set; }
        public TransactionType TransactionType { get; set; }

        //Relationship with Account
        public string AccountNumber { get; set; }
        public Account Account { get; set; }

    }
}
