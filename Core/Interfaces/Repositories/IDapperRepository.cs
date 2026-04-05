using Dapper;
using System.Data;

namespace Core.Interfaces.Repositories
{
    public interface IDapperRepository
    {
        Task<IEnumerable<T>> QueryAsync<T>(string procedure, DynamicParameters parameters);
        Task<T> QuerySingleAsync<T>(string procedure, DynamicParameters parameters);
        Task<int>ExecuteAsync(string procedure, DynamicParameters parameters);
        Task<T> ExecuteAsync<T>(string procedure, DynamicParameters parameters);
        Task<DataTable> QueryDataTableAsync(string procedure, DynamicParameters parameters);
        Task<DataTable> GetDataTableAsync(string sp, DynamicParameters parameters);
    }
}
