using System;

namespace NicheTranferUtility
{
    public class tbl_Import_POLine
    {
        // bigint NOT NULL
        public long UID { get; set; }

        // bigint NULL
        public long? PUID { get; set; }

        // tinyint NULL
        public byte? Version { get; set; }

        // tinyint NULL
        public byte? SystemFlag_Active { get; set; }

        // bigint NULL
        public long? OwnerUID { get; set; }

        // int NULL
        public int? PO_No { get; set; }

        // varchar(40) NULL
        public string? IssuedLocation { get; set; }

        // varchar(40) NULL
        public string? StyleCode { get; set; }

        // decimal(18,2) NULL
        public decimal? Cost { get; set; }

        // decimal(18,2) NULL
        public decimal? Retail { get; set; }

        // varchar(40) NULL
        public string? ColorCode { get; set; }

        // decimal(10,3) NULL
        public decimal? S1 { get; set; }
        public decimal? S2 { get; set; }
        public decimal? S3 { get; set; }
        public decimal? S4 { get; set; }
        public decimal? S5 { get; set; }
        public decimal? S6 { get; set; }
        public decimal? S7 { get; set; }
        public decimal? S8 { get; set; }
        public decimal? S9 { get; set; }
        public decimal? S10 { get; set; }
        public decimal? S11 { get; set; }
        public decimal? S12 { get; set; }
        public decimal? S13 { get; set; }
        public decimal? S14 { get; set; }
        public decimal? S15 { get; set; }
        public decimal? S16 { get; set; }
        public decimal? S17 { get; set; }
        public decimal? S18 { get; set; }
        public decimal? S19 { get; set; }
        public decimal? S20 { get; set; }

        // text NULL
        public string? LineNotes { get; set; }
    }
}
