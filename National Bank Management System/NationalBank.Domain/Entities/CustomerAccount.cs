using System;
using System.Collections.Generic;
using System.Text;
using NationalBank.Domain.Enums;

namespace NationalBank.Domain.Entities
{
    public class CustomerAccount
    {
        public OwnershipType OwnershipType { get; set; }
        public DateTime OwnershipStartDate { get; set; }
        public AccountStatus AccountStatus { get; set; }

        //Relationship with Customer and Account
        public int CustomerId { get; set; }
        public string AccountNumber { get; set; }

        public Customer Customer { get; set; }
        public Account Account { get; set; }
    }
}
