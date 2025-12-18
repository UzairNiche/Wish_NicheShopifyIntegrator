using Dapper;
using Microsoft.Extensions.Configuration;
using NicheMuhanCoporateApi;
using NicheTranferUtility;
using NicheTranferUtility.Models;
using NicheTranferUtility.Services.Serv;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows;

namespace NicheTranferUtility
{
    public class ProductRepository : IProductRepository
    {
        private readonly IDapperHelper _contextDb;

        private readonly GetStyleERPDataServ _getStyleERPData;

        private readonly GetInvoiceERPDataServ _getInvoiceERPData;
        public ProductRepository(IDapperHelper dapper)
        {
            _contextDb = dapper;
            // _getStyleERPData = getStyleERPData;

            // ✅ Correct: pass only what GetStyleERPData actually needs
            _getStyleERPData = new GetStyleERPDataServ((DapperHelper)dapper);
            _getInvoiceERPData = new GetInvoiceERPDataServ((DapperHelper)dapper);
        }
        //public ProductRepository(IDapperHelper dapper,GetStyleERPData  getStyleERPData)
        //{
        //    _contextDb = dapper;
        //     _getStyleERPData = getStyleERPData;
        //}

        public async Task<IEnumerable<Season>> GetSeasonFromERP()
        {
            const string query = @"SELECT
                                seasonID,
                                season,
                                description,
                                companyid
                                From tblSeason";
            var connection =  _contextDb.CreateERPConnection();
            var seasons = await connection.QueryAsync<Season>(query);

            return seasons;
        }

        public Task<IEnumerable<PricePoint>> GetPricePointsFromERP()
        {
            const string query = @"SELECT
                                PricePointID,
                                PricePointDescription
                                FROM tblPricePoint";
            var connection = _contextDb.CreateERPConnection();
            var pricePoints = connection.QueryAsync<PricePoint>(query);
            return pricePoints;
        }

        public async Task<StyleCountInfo> GetStyleCountInfoFromERP()
        {
            const string query = @"SELECT
                                        Count(*) AS AllStyleCount,
                                        Sum(Abs([Tag])) AS TaggesStyleCount,
                                        Count(*) - Sum(Abs([Tag])) AS UnTaggedStyleCount
                                   FROM tblGarments;";
            var connection = _contextDb.CreateERPConnection();
            var styleCountInfo = await connection.QueryFirstAsync<StyleCountInfo>(query);
            return styleCountInfo;
        }

        public async Task<OrderCountInfo> GetOrderCountInfoFromERP()
        {
            const string query = @"SELECT
                                        Count(*) AS AllOrderCount,
                                        Sum(Abs([Tag])) AS TaggesOrderCount,
                                        Count(*) - Sum(Abs([Tag])) AS UnTaggedOrderCount
                                    FROM tblGarmentSalesOrder;";
            var connection = _contextDb.CreateERPConnection();
            var orderCountInfo = await connection.QueryFirstAsync<OrderCountInfo>(query);
            return orderCountInfo;
        }
        public async Task<InvoiceCountINfo> GetInvoiceCountInfoFromERP()
        {
            const string query = @"SELECT
                                        Count(*) AS AllInvoiceCount,
                                        Sum(Abs([Tag])) AS TaggesInvoiceCount,
                                        Count(*) - Sum(Abs([Tag])) AS UnTaggedInvoiceCount
                                    FROM tblInvoice;";
            var connection = _contextDb.CreateERPConnection();
            var invoiceCountInfo = await connection.QueryFirstAsync<InvoiceCountINfo>(query);
            return invoiceCountInfo;
        }
        public  async Task<IEnumerable<Order>> GetOrdersFromERP()
        {
            const string query = @"select TOP 200 
                                    GarmentSalesOrderId,
                                    GarmentSalesORderNumber,
                                    Date,
                                    DeliveryName
                                     From 
                                    tblGarmentSalesOrder
                                    order by  GarmentSalesORderNumber desc";
            var connection = _contextDb.CreateERPConnection();
            return  await connection.QueryAsync<Order>(query);

        }
        public async Task<IEnumerable<Invoice>> GetInvoicesForSelectionAsync()
        {
            const string query = @"select TOP 200 
                                    InvoiceID,
                                    InvoiceNumber,
                                    Date,
                                    DeliveryName
                                     From 
                                    tblInvoice
                                    order by  InvoiceNumber desc";
            var connection = _contextDb.CreateERPConnection();
            return await connection.QueryAsync<Invoice>(query);
        }

        public Task<IEnumerable<Location>> GetLocationsFromERP()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<SalesOrder>> GetSalesOrdersForSelectionAsync()
        {
          //  Console.WriteLine(_getStyleERPData.GetStyleColorsERP());
            throw new NotImplementedException();
        }

        //From RMS
        public async Task<IEnumerable<string>> GetReceiveingLocationsFromRMS()
        {
            const string query = @"
                            SELECT Name
                            FROM tbl_System_Location
                            WHERE Name <> 'HeadOffice'
                            ORDER BY Name;";

            using var connection = _contextDb.CreateRMSConnection();
            return await connection.QueryAsync<string>(query);
        }

        public async Task<IEnumerable<string>> GetIssueLocationsFromRMS()
        {
            const string query = @"
                                    SELECT Name
                                    FROM tbl_System_Location
                                    WHERE Name <> 'Sutherland';";
            using var connection = _contextDb.CreateRMSConnection();
            return await connection.QueryAsync<string>(query);
        }






        #region Transfer Style ERP TO RMS

        public async Task<bool> TransferTagedStyleERPtoRMS(StyleTransferFilter filter,long auditId)
        {
            try
            {
                // Season
                await _getStyleERPData.ImportSeasonFromERP(filter);

                await _getStyleERPData.InsertAllColorsFromERP(filter);
                await _getStyleERPData.InsertAllSizesFromERP(filter);

                // 🔹 GET styles once (NO QUERY CHANGE)
                var styles = await _getStyleERPData.GetStylesERP(filter);

                foreach (var style in styles)
                {
                    try
                    {
                        style.Code = style.Code?.Trim().ToLower();

                        // existing logic
                        await _getStyleERPData.InsertStyleIfNotExistsAsync(style);

                        // ✅ ADD: audit detail (Inserted or Skipped)
                        await InsertStyleTransferAuditDetailAsync(
                            auditId,
                            style.Code!,
                            style.Brand,
                            style.Season,
                            "Inserted",
                            "Processed successfully"
                        );
                    }
                    catch (Exception ex)
                    {
                        // ✅ ADD: audit detail (Failed)
                        await InsertStyleTransferAuditDetailAsync(
                            auditId,
                            style.Code ?? "UNKNOWN",
                            style.Brand,
                            style.Season,
                            "Failed",
                            ex.Message
                        );

                        throw;
                    }
                }

                // existing
                await _getStyleERPData.TransferStyleItemsAsync(filter);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Transfer failed: {ex.Message}", "Error");
                return false;
            }
        }

        #endregion


        #region Audit 
        public async Task<long> CreateStyleTransferAuditAsync( StyleTransferFilter filter)
        {
            const string sql = @"
                                INSERT INTO StyleTransferAudit
                                (TransferType, FilterType, StartTime, Status, MachineName, UserName)
                                VALUES
                                ('Styles', @FilterType, GETDATE(), 'Started', @Machine, @User);

                                SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
                            ";

            using var conn = _contextDb.CreateUtilityDBConnection();
            return await conn.ExecuteScalarAsync<long>(sql, new
            {
                FilterType = filter.ToString(),
                Machine = Environment.MachineName,
                User = Environment.UserName
            });
        }

        public async Task UpdateStyleTransferAuditAsync(long auditId,bool success,string? errorMessage,int totalFound,  int totalInserted)
        {
            const string sql = @"
                            UPDATE StyleTransferAudit
                            SET
                                EndTime = GETDATE(),
                                Status = @Status,
                                ErrorMessage = @ErrorMessage,
                                TotalStylesFound = @Found,
                                TotalStylesInserted = @Inserted
                            WHERE AuditId = @AuditId;
    ";

            using var conn = _contextDb.CreateUtilityDBConnection();
            await conn.ExecuteAsync(sql, new
            {
                AuditId = auditId,
                Status = success ? "Success" : "Failed",
                ErrorMessage = errorMessage,
                Found = totalFound,
                Inserted = totalInserted
            });
        }
               
        public async Task InsertStyleTransferAuditDetailAsync(long auditId,string styleCode,string? brand,string? season,string status,string? remarks)
        {
            const string sql = @"
                                INSERT INTO StyleTransferAuditDetails
                                (
                                    AuditId,
                                    StyleCode,
                                    Brand,
                                    Season,
                                    TransferStatus,
                                    Remarks
                                )
                                VALUES
                                (
                                    @AuditId,
                                    @StyleCode,
                                    @Brand,
                                    @Season,
                                    @Status,
                                    @Remarks
                                );
                        ";

            using var conn = _contextDb.CreateUtilityDBConnection();
            await conn.ExecuteAsync(sql, new
            {
                AuditId = auditId,
                StyleCode = styleCode,
                Brand = brand,
                Season = season,
                Status = status,
                Remarks = remarks
            });
        }


        #endregion


        #region Transfer Invoice ERP TO RMS
        public async Task<bool> TransferTagedInvoiceERPtoRMS( string issueLocation, string ReceivingLocation, string RetailPrice,string costPrice )
        {
            try
            {  
                // Implement the logic to transfer tagged invoices from ERP to RMS
                await _getInvoiceERPData.InsertAllInvoiceFromERP(issueLocation, ReceivingLocation);

                //line items
                await _getInvoiceERPData.InsertAllPOLinesFromERP();

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Transfer failed: {ex.Message}", "Error");
                return false;
            }
        }

       public async Task<bool> TransferTagedInvoiceItemERPtoRMS()
        {
            try
            {
                // Implement the logic to transfer tagged invoices from ERP to RMS
                await _getInvoiceERPData.InsertAllPOLinesFromERP();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Transfer failed: {ex.Message}", "Error");
                return false;
            }
        }
        #endregion






    }
}
