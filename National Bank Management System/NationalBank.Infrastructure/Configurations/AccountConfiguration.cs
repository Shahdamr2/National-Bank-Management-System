using System;
using System.Collections.Generic;
using System.Text;
using NationalBank.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace NationalBank.Infrastructure.Configurations
{
    public class AccountConfiguration:IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.HasKey(a => a.AccountNumber);
            builder.Property(a => a.AccountType).IsRequired();
            builder.Property(a => a.OpeningDate).IsRequired();
            builder.Property(a => a.BranchCode)
                .IsRequired()
                .HasMaxLength(10);

            builder.HasOne(a => a.Branch)
                .WithMany(b => b.Accounts)
                .HasForeignKey(a => a.BranchCode);
        }
    
    }
}
