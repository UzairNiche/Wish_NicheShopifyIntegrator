using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NicheTranferUtility.Models
{
    public class Order
    {
        public int GarmentSalesOrderId { get; set; }
        public string GarmentSalesORderNumber { get; set; }
        public DateTime Date { get; set; }
        public string DeliveryName { get; set; }

    }
}
