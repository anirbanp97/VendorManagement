using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using VendorManagement.Core.Entities;
using VendorManagement.Infrastructure.Config.EntityConfigurations;

namespace VendorManagement.Infrastructure.Data
{
    /// <summary>
    /// ApplicationDbContext Class — EF Core For Data base making ।
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSet: Vendor
        public DbSet<Vendor> Vendors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // VendorConfiguration 
            modelBuilder.ApplyConfiguration(new VendorConfiguration());

            base.OnModelCreating(modelBuilder);
        }
    }
}
