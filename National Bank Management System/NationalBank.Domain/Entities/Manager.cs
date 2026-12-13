using System;
using System.Collections.Generic;
using System.Text;
using NationalBank.Domain.Enums;

namespace NationalBank.Domain.Entities
{
    public class Manager
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime HireDate { get; set; }
        //Relationship with branch
        public string BranchCode { get; set; }
        public Branch Branch { get; set; }

    }
}
