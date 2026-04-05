using Core.Interfaces.Repositories;
using Dapper;
using Infrastructure.Data;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class DapperRepository: IDapperRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;
        

        public DapperRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory=connectionFactory;
        }

        public async Task<IEnumerable<T>> QueryAsync<T>(string procedure, DynamicParameters parameters)
        {
            using var connection = _connectionFactory.CreateConnection();
            return await connection.QueryAsync<T>(procedure, parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<T> QuerySingleAsync<T>(string procedure, DynamicParameters parameters)
        {
            using var connection = _connectionFactory.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<T>(procedure,parameters, commandType: CommandType.StoredProcedure);
        }
        public async Task<int> ExecuteAsync(string procedure, DynamicParameters parameters)
        {
            using var connection=_connectionFactory.CreateConnection();
            return await connection.ExecuteAsync(procedure, parameters, commandType: CommandType.StoredProcedure);
        }
        public async Task<T> ExecuteAsync<T>(string procedure, DynamicParameters parameters)
        {
            using var connection=_connectionFactory.CreateConnection();
            return await connection.ExecuteScalarAsync<T>(procedure, parameters, commandType: CommandType.StoredProcedure);
        }
        public async Task<DataTable> QueryDataTableAsync(string procedure, DynamicParameters parameters)
        {
            using var connection = _connectionFactory.CreateConnection();

            if (connection is DbConnection dbConnection)
            {
                if (dbConnection.State != ConnectionState.Open)
                    await dbConnection.OpenAsync();
            }
            else
            {
                if (connection.State != ConnectionState.Open)
                    connection.Open();
            }

            using var reader = await connection.ExecuteReaderAsync(
                procedure,
                parameters,
                commandType: CommandType.StoredProcedure
            );

            var dataTable = new DataTable();
            dataTable.Load(reader); // Fast in-memory load

            return dataTable;
        }
        public async Task<DataTable> GetDataTableAsync(string sp, DynamicParameters parameters)
        {
            using var connection = _connectionFactory.CreateConnection(); ; // already injected

            var reader = await connection.ExecuteReaderAsync(
                sp,
                parameters,
                commandType: CommandType.StoredProcedure
            );

            var dt = new DataTable();
            dt.Load(reader);

            return dt;
        }
    }
}
