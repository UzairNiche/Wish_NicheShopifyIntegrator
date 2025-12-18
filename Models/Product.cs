using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NicheTranferUtility
{
    public class Product
    {
    }

    public class Location
    {
        public int LocationId { get; set; }
        public string LocationName { get; set; }
    }

    public class SalesOrder
    {
        public string OrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        // Add more fields as needed
    }
    public class Invoice
    {
        public int InvoiceID { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime Date { get; set; }
        public string DeliveryName { get; set; }

    }
}
