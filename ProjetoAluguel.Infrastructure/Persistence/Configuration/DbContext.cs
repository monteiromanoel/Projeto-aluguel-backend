using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using ProjetoAluguel.Infrastructure.Persistence.Interfaces;
using System.Data;

namespace ProjetoAluguel.Infrastructure.Persistence.Configuration
{
    public sealed class DbContext : IDisposable
    {
        public SqlConnection Connection { get; }
        public IDbTransaction Transaction { get; set; }
        private ILogger<DbContext> Logger { get; set; }

        public DbContext(IConnectionConfig connectionConfig, ILogger<DbContext> logger)
        {
            logger.LogDebug("Creating Connection");
            var stringConnection = connectionConfig.GetConnectionString();
            Connection = new SqlConnection(stringConnection);
            Connection.Open();
            Logger = logger;
        }

        public void Dispose()
        {
            Logger.LogDebug("Closing Connection");
            if (Connection?.State == ConnectionState.Open)
            {
                Connection?.Close();
            }

            Connection?.Dispose();
            Transaction?.Dispose();

            GC.SuppressFinalize(this);
        }
    }
}
