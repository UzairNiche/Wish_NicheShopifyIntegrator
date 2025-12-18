using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NicheTranferUtility
{
    public class tbl_Import_Suppliers
    {
            public long UID { get; set; }                    // NOT NULL
            public long? PUID { get; set; }                  // Nullable
            public byte? Version { get; set; }
            public byte? SystemFlag_Active { get; set; }
            public long? OwnerUID { get; set; }

            public string? Code { get; set; }
            public string? Name { get; set; }
            public string? Contact { get; set; }
            public string? Phone { get; set; }
            public string? Contact_Email { get; set; }
            public string? Fax { get; set; }
            public string? Add1 { get; set; }
            public string? Add2 { get; set; }
            public string? City { get; set; }
            public string? State { get; set; }
            public string? Country { get; set; }
            public string? Zip { get; set; }

            public decimal? Default_Markup { get; set; }

            public string? URL { get; set; }
            public string? Customer_AccountNo { get; set; }
            public string? Notes { get; set; }               // TEXT type → string
            public string? Active { get; set; }

    }
}
