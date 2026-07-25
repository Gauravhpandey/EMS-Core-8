using Dapper;
using EMS.Application.Common.Interfaces;
using EMS.Application.Departments.DTOs;
using EMS.Application.Departments.Interfaces;

namespace EMS.Infrastructure.Repositories.Dapper
{
    public class DepartmentReadRepository : IDepartmentReadRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public DepartmentReadRepository(
            IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<DepartmentDto>> GetAllAsync()
        {
            const string sql = """
                SELECT
                    Id,
                    Name,
                    Code,
                    IsActive
                FROM Departments
                WHERE IsActive = 1
                ORDER BY Name;
                """;

            using var connection = _connectionFactory.CreateConnection();

            return await connection.QueryAsync<DepartmentDto>(sql);
        }
    }
}