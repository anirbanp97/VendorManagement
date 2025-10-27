using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VendorManagement.Core.DTOs;
using VendorManagement.Core.Entities;

namespace VendorManagement.Core.Interfaces
{
    /// <summary>
    /// Vendor- repository ।
    ///  paging  tuple- (Items, TotalCount)।
    /// Infrastructure- EFCore ADO.NET 
    /// </summary>
    public interface IVendorRepository : IRepository<Vendor>
    {
        /// <summary>
        /// return on search value 
        /// </summary>
        Task<(IEnumerable<Vendor> Items, int TotalCount)> SearchAsync(VendorSearchDto searchDto, int pageIndex, int pageSize);

        /// <summary>
        ///  vendor finding code and email
        /// </summary>
        Task<Vendor?> GetByCodeAsync(string vendorCode);

       
    }
}
