using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Erp.ReportDesigner.DataConnections;

public interface IDataConnectionManager
{
    Task InitializeDatabaseAsync();
}

public class DataConnectionManager : IDataConnectionManager
{
    private readonly IRepository<JsonDataConnectionDescription, int> _jsonDataConnectionRepository;
    private readonly IRepository<SqlDataConnectionDescription, int> _sqlDataConnectionRepository;

    public DataConnectionManager(
        IRepository<JsonDataConnectionDescription, int> jsonDataConnectionRepository,
        IRepository<SqlDataConnectionDescription, int> sqlDataConnectionRepository)
    {
        _jsonDataConnectionRepository = jsonDataConnectionRepository;
        _sqlDataConnectionRepository = sqlDataConnectionRepository;
    }

    public async Task InitializeDatabaseAsync()
    {
        var nwindJsonDataConnectionName = "NWindProductsJson";
        var jsonExists = await _jsonDataConnectionRepository.AnyAsync(x => x.Name == nwindJsonDataConnectionName);
        if (!jsonExists)
        {
            var newData = new JsonDataConnectionDescription
            {
                Name = nwindJsonDataConnectionName,
                DisplayName = "Northwind Products (JSON)",
                ConnectionString = "Uri=Data/nwind.json"
            };
            await _jsonDataConnectionRepository.InsertAsync(newData);
        }

        var nwindSqlDataConnectionName = "NWindConnectionString";
        var sqlExists = await _sqlDataConnectionRepository.AnyAsync(x => x.Name == nwindSqlDataConnectionName);
        if (!sqlExists)
        {
            var newData = new SqlDataConnectionDescription
            {
                Name = nwindSqlDataConnectionName,
                DisplayName = "Northwind Data Connection",
                ConnectionString = "XpoProvider=MSSqlServer;Data Source=localhost;Initial Catalog=Northwind;User Id=sa;Password=YourPassword123!;TrustServerCertificate=True"
            };
            await _sqlDataConnectionRepository.InsertAsync(newData);
        }

        var reportsDataConnectionName = "ReportsDataSqlite";
        var reportsDataExists = await _sqlDataConnectionRepository.AnyAsync(x => x.Name == reportsDataConnectionName);
        if (!reportsDataExists)
        {
            var newData = new SqlDataConnectionDescription
            {
                Name = reportsDataConnectionName,
                DisplayName = "Reports Data (Demo)",
                ConnectionString = "XpoProvider=MSSqlServer;Data Source=localhost;Initial Catalog=ErpReportDesigner;User Id=sa;Password=YourPassword123!;TrustServerCertificate=True"
            };
            await _sqlDataConnectionRepository.InsertAsync(newData);
        }
    }
}
