using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NicheTranferUtility
{ 
    public class tbl_Import_Colors
    {
        public long UID { get; set; }               // bigint - NOT NULL
        public long? PUID { get; set; }             // bigint - NULL
        public byte? Version { get; set; }          // tinyint - NULL
        public byte? SystemFlag_Active { get; set; } // tinyint - NULL
        public long? OwnerUID { get; set; }         // bigint - NULL

        public string? GroupName { get; set; }      // varchar(40) - NULL
        public string? ColorCode { get; set; }      // varchar(40) - NULL
        public string? ColorDesc { get; set; }      // varchar(40) - NULL
    }
}
