using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NicheTranferUtility
{ 
    public class tbl_Import_PO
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

        // varchar(40) NULL
        public string? SupplierCode { get; set; }

        // varchar(40) NULL
        public string? Venodr_PO_No { get; set; }

        // int NULL
        public int? PONo { get; set; }

        // varchar(40) NULL
        public string? ReceivingLocation { get; set; }

        // varchar(40) NULL
        public string? IssuedLocation { get; set; }

        // varchar(40) NULL
        public string? BilltoLocation { get; set; }

        // datetime NULL
        public DateTime? OrderDate { get; set; }

        // datetime NULL
        public DateTime? ShipDate { get; set; }

        // datetime NULL
        public DateTime? CancelDate { get; set; }

        // text NULL
        public string? Notes { get; set; }

    }
}
