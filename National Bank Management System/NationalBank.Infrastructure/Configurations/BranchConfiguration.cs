using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using NationalBank.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NationalBank.Infrastructure.Configurations
{
    public class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.HasKey(b => b.Code);

            builder.Property(b => b.Code)
                .IsRequired()
                .HasMaxLength(10);
            builder.Property(b => b.Name).IsRequired().HasMaxLength(100);
            builder.Property(b => b.Address).IsRequired().HasMaxLength(200);
            builder.Property(b => b.PhoneNumber).IsRequired().HasMaxLength(15);

            builder.HasData(
                 new Branch
                 {
                     Code = "CAI-01",
                     Name = "Cairo Main Branch",
                     Address = "Cairo",
                     PhoneNumber = "01012345678"
                 },
                 new Branch
                 {
                     Code = "ALX-01",
                     Name = "Alexandria Branch",
                     Address = "Alexandria",
                     PhoneNumber = "01098765432"
                 }
             );


        }

    }
}
