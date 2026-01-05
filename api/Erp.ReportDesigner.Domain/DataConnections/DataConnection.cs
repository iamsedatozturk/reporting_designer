using Volo.Abp.Domain.Entities;

namespace Erp.ReportDesigner.DataConnections;

public abstract class DataConnection : Entity<int>
{
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string ConnectionString { get; set; } = string.Empty;
}

public class SqlDataConnectionDescription : DataConnection 
{ 
}

public class JsonDataConnectionDescription : DataConnection 
{ 
}
