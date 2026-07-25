using System.Data;
using EMS.Application.Common.Interfaces;
using Microsoft.Data.SqlClient;

namespace EMS.Infrastructure.Data.Dapper
{
    public class SqlConnectionFactory : IDbConnectionFactory
    {
        private readonly string _connectionString;

        public SqlConnectionFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        public IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}