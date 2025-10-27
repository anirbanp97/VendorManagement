using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VendorManagement.Core.Enums;

namespace VendorManagement.Core.Entities
{
    /// <summary>
    /// Vendor Enitities make database make 
    /// </summary>
    public class Vendor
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
        public VendorStatus Status { get; set; }             // Active / Inactive
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
