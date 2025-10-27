using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VendorManagement.Core.Entities;

namespace VendorManagement.Infrastructure.Config.EntityConfigurations
{
    /// <summary>
    /// Vendor for Fluent API Configuration ।
    /// </summary>
    public class VendorConfiguration : IEntityTypeConfiguration<Vendor>
    {
        public void Configure(EntityTypeBuilder<Vendor> builder)
        {
            builder.ToTable("Vendors");

            builder.HasKey(v => v.VendorId);

            builder.Property(v => v.VendorCode)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(v => v.VendorName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(v => v.VendorEmail)
                .HasMaxLength(100);

            builder.Property(v => v.CountryName)
                .HasMaxLength(100);

            builder.Property(v => v.VATRegistrationNo)
                .HasMaxLength(50);

            builder.Property(v => v.CreatedAt)
                .HasDefaultValueSql("GETDATE()");
        }
    }
}
