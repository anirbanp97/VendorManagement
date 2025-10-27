using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VendorManagement.Core.Interfaces;
using VendorManagement.Infrastructure.Data;

namespace VendorManagement.Infrastructure.Repositories
{
    /// <summary>
    /// UnitOfWork pattern — সব repository ও SaveChanges একসাথে manage করতে।
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        //private readonly ApplicationDbContext _context;
        //public IVendorRepository Vendors { get; }

        //public UnitOfWork(ApplicationDbContext context, IVendorRepository vendorRepository)
        //{
        //    _context = context;
        //    Vendors = vendorRepository;
        //}

        //public async Task<int> SaveChangesAsync()
        //{
        //    return await _context.SaveChangesAsync();
        //}

        //public void Dispose()
        //{
        //    _context.Dispose();
        //}
        private readonly ApplicationDbContext _context;
        public IVendorRepository Vendors { get; }

        public UnitOfWork(ApplicationDbContext context, IVendorRepository vendorRepository)
        {
            _context = context;
            Vendors = vendorRepository;
        }

        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

        public void Dispose() => _context.Dispose();
    }
}
