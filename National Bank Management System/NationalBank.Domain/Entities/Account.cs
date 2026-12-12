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

    }
}
