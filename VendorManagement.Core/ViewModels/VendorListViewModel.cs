using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VendorManagement.Core.DTOs;

namespace VendorManagement.Core.ViewModels
{
    /// <summary>
    /// Razor view- viewmodel
    /// Contains items + paging metadata
    /// </summary>
    public class VendorListViewModel
    {
        public IEnumerable<VendorDto> Items { get; set; }
        public int TotalCount { get; set; }

        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // convenience property to compute total pages (view-)
        public int TotalPages => PageSize == 0 ? 0 : (int)System.Math.Ceiling((double)TotalCount / PageSize);
    }
}
