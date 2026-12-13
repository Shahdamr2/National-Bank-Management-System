using System;
using System.Collections.Generic;
using System.Text;
using NationalBank.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace NationalBank.Infrastructure.Configurations
{
    public class TransactionConfiguration: IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.HasKey(t => t.TransactionNumber);
            builder.Property(t => t.Amount).IsRequired();
            builder.Property(t => t.TransactionDate).IsRequired();
            builder.Property(t => t.Note).HasMaxLength(200);
            builder.Property(t => t.TransactionType).IsRequired();
            builder.Property(t => t.AccountNumber).IsRequired();
            builder.HasOne(t => t.Account)
                .WithMany(a => a.Transactions)
                .HasForeignKey(t => t.AccountNumber);
        }
    
    }
}
