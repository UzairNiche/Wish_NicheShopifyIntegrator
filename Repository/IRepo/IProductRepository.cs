using NicheTranferUtility.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NicheTranferUtility
{
    public interface IProductRepository
    {
        //Task<IEnumerable<Product>> GetAllProductsAsync();

       public Task<IEnumerable<Season>> GetSeasonFromERP();

        public Task<IEnumerable<PricePoint>> GetPricePointsFromERP();

        public Task<StyleCountInfo> GetStyleCountInfoFromERP ();
        public Task<OrderCountInfo> GetOrderCountInfoFromERP ();
        public Task<InvoiceCountINfo> GetInvoiceCountInfoFromERP ();
        public Task<IEnumerable<Order>> GetOrdersFromERP ();

        //Transfer styles from ERP to RMS
       // Task<bool> TransferTagedStyleERPtoRMS();

        //trasfer invoice  from ERP to RMS

        Task<bool> TransferTagedInvoiceERPtoRMS(string issueLocation, string ReceivingLocation, string RetailPrice, string costPrice);
        

            // === NEW: For Dropdowns ===

            /// <summary>
            /// Gets list of locations (Issue From / Receiving)
            /// </summary>
            Task<IEnumerable<Location>> GetLocationsFromERP();

        /// <summary>
        /// Gets list of Sales Orders for the "OR Choose Sales Order:" dropdown
        /// </summary>
        Task<IEnumerable<SalesOrder>> GetSalesOrdersForSelectionAsync();

        /// <summary>
        /// Gets list of Invoices for the "OR Choose Invoice:" dropdown
        /// </summary>
        Task<IEnumerable<Invoice>> GetInvoicesForSelectionAsync();


        //RMS
        Task<IEnumerable<string>> GetReceiveingLocationsFromRMS();

        Task<IEnumerable<string>> GetIssueLocationsFromRMS();




    }
}
