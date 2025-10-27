using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VendorManagement.Core.DTOs;

namespace VendorManagement.Core.Interfaces
{
    /// <summary>
    /// Service  — Controller ।
    /// DTO/VM  abstraction ।
    /// </summary>
    public interface IVendorService
    {
        Task<VendorDto> GetByIdAsync(int id);
        Task<(IEnumerable<VendorDto> Items, int TotalCount)> SearchAsync(VendorSearchDto searchDto);
        Task<int> CreateAsync(VendorCreateDto createDto);      
        Task UpdateAsync(int id, VendorCreateDto updateDto);    
        Task DeleteAsync(int id);
    }
}
