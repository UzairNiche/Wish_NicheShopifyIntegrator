using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NicheTranferUtility
{
    public class tbl_Import_Seasons
    {

            public long UID { get; set; }              // NOT NULL
            public long? PUID { get; set; }            // Nullable
            public byte? Version { get; set; }
            public byte? SystemFlag_Active { get; set; }
            public long? OwnerUID { get; set; }

            public string? Code { get; set; }          // varchar(40)
            public string? Description { get; set; }   // varchar(40)
        

    }
}
