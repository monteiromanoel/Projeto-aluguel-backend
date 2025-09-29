namespace ProjetoAluguel.Infrastructure.Persistence.Configuration
{
    public class ConnectionConfig
    {
        private readonly string _connection;

        public ConnectionConfig(string connection)
        {
            _connection = connection;
        }

        public string GetConnectionString()
        {
            return _connection;
        }
    }
}
