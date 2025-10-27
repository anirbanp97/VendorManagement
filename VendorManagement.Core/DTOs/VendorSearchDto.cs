using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VendorManagement.Core.DTOs
{
    /// <summary>
    /// Search filter DTO — controller through service/repository-
    /// </summary>
    public class VendorSearchDto
    {
        public string Keyword { get; set; }           
        public string CountryName { get; set; }       
        public int? Status { get; set; }             
        
    }
}
