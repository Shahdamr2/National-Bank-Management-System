using System;
using System.Collections.Generic;
using System.Text;

namespace NationalBank.Domain.Entities
{
    public class Branch
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public Manager Manager { get; set; }
        //Relationship with Account
        public ICollection<Account> Accounts { get; set; } = new List<Account>();



    }
}
