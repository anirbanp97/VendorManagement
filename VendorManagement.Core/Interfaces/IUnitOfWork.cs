using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VendorManagement.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IVendorRepository Vendors { get; }
        Task<int> SaveChangesAsync();
    }
}
