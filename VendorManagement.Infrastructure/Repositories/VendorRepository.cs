using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VendorManagement.Core.DTOs;
using VendorManagement.Core.Entities;
using VendorManagement.Core.Enums;
using VendorManagement.Core.Interfaces;
using VendorManagement.Infrastructure.Data;

namespace VendorManagement.Infrastructure.Repositories
{
    /// <summary>
    /// VendorRepository —  Vendor entity- custom query ।
    /// </summary>
    public class VendorRepository : RepositoryBase<Vendor>, IVendorRepository
    {
        public VendorRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<(IEnumerable<Vendor> Items, int TotalCount)> SearchAsync(VendorSearchDto searchDto, int pageIndex, int pageSize)
        {
            var query = _context.Vendors.AsQueryable();

            if (!string.IsNullOrEmpty(searchDto.Keyword))
            {
                query = query.Where(v => v.VendorName.Contains(searchDto.Keyword) ||
                                         v.VendorCode.Contains(searchDto.Keyword) ||
                                         v.CountryName.Contains(searchDto.Keyword));
            }

            if (searchDto.Status.HasValue)
            {
                //query = query.Where(v => v.Status == searchDto.Status.Value);
                query = query.Where(v => v.Status == VendorStatus.Active);
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(v => v.VendorName)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
        public async Task<Vendor?> GetByCodeAsync(string vendorCode)
        {
            return await _context.Vendors
                .FirstOrDefaultAsync(v => v.VendorCode == vendorCode);
        }
    }
}
