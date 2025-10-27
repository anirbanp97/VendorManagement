using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VendorManagement.Core.DTOs;
using VendorManagement.Core.Enums;

namespace VendorManagement.Core.ViewModels
{
    /// <summary>
    /// Search partial- viewmodel — UI to binding 
    /// </summary>
    public class VendorSearchViewModel
    {
        public VendorSearchDto Search { get; set; } = new VendorSearchDto();

        // page size dropdown-
        public IEnumerable<int> PageSizeOptions { get; set; } = new[] { 10, 25, 50, 100 };

        // convenience: status options (view- use)
        public IEnumerable<KeyValuePair<int, string>> StatusOptions { get; set; } =
            new[]
            {
                new KeyValuePair<int, string>((int)VendorStatus.Active, "Active"),
                new KeyValuePair<int, string>((int)VendorStatus.Inactive, "Inactive")
            };
    }
}
