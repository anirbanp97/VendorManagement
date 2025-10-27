using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VendorManagement.Core.Enums;

namespace VendorManagement.Core.DTOs
{
    /// <summary>
    /// Vendor- (transfer) DTO
    /// </summary>
    public class VendorDto
    {
        public int VendorId { get; set; }
        public string VendorCode { get; set; }
        public string VendorName { get; set; }
        public string VendorEmail { get; set; }
        public string VATRegistrationNo { get; set; }
        public string CountryName { get; set; }
        public bool GovernmentOfficial { get; set; }
        public bool InteractingWithGovernment { get; set; }
        public string VendorActivities { get; set; }
        public string AddedBy { get; set; }
        public VendorStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
