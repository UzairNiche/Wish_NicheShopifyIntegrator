using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NicheTranferUtility
{
    public class tbl_Import_Products
    {
        // bigint NOT NULL
        public long UID { get; set; }

        // bigint NULL (default 0)
        public long? PUID { get; set; }

        // tinyint NULL (default 0)
        public byte? Version { get; set; }

        // tinyint NULL (default 0)
        public byte? SystemFlag_Active { get; set; }

        // bigint NULL (default 0)
        public long? OwnerUID { get; set; }

        // varchar(40)
        public string? StyleCode { get; set; }

        // varchar(40)
        public string? Desc1 { get; set; }

        // varchar(40)
        public string? SizePGroupName { get; set; }

        // varchar(40)
        public string? SizePCode { get; set; }

        // varchar(40)
        public string? ColorGroupName { get; set; }

        // varchar(40)
        public string? ColorCode { get; set; }

        // varchar(40)
        public string? SupplierCode { get; set; }

        // varchar(40)
        public string? SupplierName { get; set; }

        // varchar(80)
        public string? Department { get; set; }

        // decimal
        public decimal? Cost { get; set; }

        // decimal
        public decimal? Retail { get; set; }

        // varchar(50)
        public string? UPC { get; set; }

        // varchar(50)
        public string? PLU { get; set; }

        // varchar(40)
        public string? SizeSGroupName { get; set; }

        // varchar(40)
        public string? SizeSCode { get; set; }

        // varchar(80)
        public string? Brand { get; set; }

        // varchar(40)
        public string? Class { get; set; }

        // varchar(40)
        public string? SubClass { get; set; }

        // varchar(40)
        public string? SeasonCode { get; set; }

        // decimal
        public decimal? MSRP { get; set; }

        // decimal
        public decimal? Markup { get; set; }

        // decimal
        public decimal? Qty { get; set; }

        // varchar(200)
        public string? Desc2 { get; set; }

        // decimal
        public decimal? Weight { get; set; }

        // varchar(40)
        public string? SizePDesc { get; set; }

        // varchar(40)
        public string? ColorDesc { get; set; }

        // varchar(40)
        public string? Fabric { get; set; }

        // varchar(40)
        public string? Collection { get; set; }

        // varchar(40)
        public string? SizeSDesc { get; set; }

        // varchar(40)
        public string? SeasonDesc { get; set; }

    }
}
