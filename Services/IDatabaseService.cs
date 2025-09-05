using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
namespace SqlToCsvEmailSender.Services
{
    public interface IDatabaseService
    {
        Task<IEnumerable<T>> QueryAsync<T>(string sql, object parameters = null);
        Task<DataTable> QueryDataTableAsync(string sql, object parameters = null);
    }
}