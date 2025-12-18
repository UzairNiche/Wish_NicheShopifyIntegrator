using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NicheTranferUtility.Models
{
    public class Season
    {
        public long seasonId { get; set; }
        public string? season { get; set; }
        public string? description { get; set; }
        public long CompanyId { get; set; }

    }

    public enum StyleTransferFilter
    {
        Tagged,
        Untagged,
        All
    }

}
