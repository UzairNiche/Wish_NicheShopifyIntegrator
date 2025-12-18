using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.OleDb;

namespace NicheMuhanCoporateApi
{
    public interface IDapperHelper
    {
        IDbConnection CreateERPConnection();      // For MS Access (ERP) 
        IDbConnection CreateRMSConnection();  // For SQL Server (RMS) 
        IDbConnection CreateUtilityDBConnection();  // For SQL Server (Utility DB)
    }

    public class DapperHelper : IDapperHelper
    {
        private readonly string _connStrErp;
        private readonly string _connStrRMS;
        private readonly string _connUtility;

        public DapperHelper(IConfiguration cfg)
        {
            _connStrErp = cfg.GetConnectionString("AccessDb")!;
            _connStrRMS = cfg.GetConnectionString("SqlConnection")!;
            _connUtility = cfg.GetConnectionString("UtilityDB")!;




        }

        // MS Access connection
        public IDbConnection CreateERPConnection() => new OleDbConnection(_connStrErp);

        // SQL Server connection
        public IDbConnection CreateRMSConnection() => new SqlConnection(_connStrRMS);

        // SQL Server connection for Utility DB
        public IDbConnection CreateUtilityDBConnection() => new SqlConnection(_connUtility);
    }
}
