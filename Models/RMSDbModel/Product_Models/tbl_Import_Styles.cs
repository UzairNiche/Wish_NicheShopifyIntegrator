using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NicheTranferUtility
{ 
    public class tbl_Import_Styles
    {
        public long UID { get; set; }                   // bigint (NOT NULL)
        public long? PUID { get; set; }                 // bigint
        public byte? Version { get; set; }              // tinyint
        public byte? SystemFlag_Active { get; set; }    // tinyint
        public long? OwnerUID { get; set; }             // bigint

        public string? Code { get; set; }               // varchar
        public string? Desc1 { get; set; }
        public string? Desc2 { get; set; }
        public string? Brand { get; set; }
        public string? Material { get; set; }

        public decimal? Cost { get; set; }              // decimal
        public decimal? Markup { get; set; }
        public decimal? Retail { get; set; }
        public decimal? MSRP { get; set; }
        public decimal? WholesalePrice { get; set; }

        public string? SupplierCode { get; set; }
        public string? SizePGroupName { get; set; }
        public string? Season { get; set; }
        public string? Department { get; set; }
        public string? Class { get; set; }
        public string? Subclass { get; set; }
        public string? SizeSGroupName { get; set; }
        public string? ColorGroupName { get; set; }
        public string? SupplierName { get; set; }

        public decimal? Weight { get; set; }
        public string? Size2_Caption { get; set; }

        public string? WebProduct { get; set; }
    }
}
