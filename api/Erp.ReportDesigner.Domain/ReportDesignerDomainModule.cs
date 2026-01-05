using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace Erp.ReportDesigner;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(ReportDesignerDomainSharedModule)
)]
public class ReportDesignerDomainModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddTransient<DataConnections.IDataConnectionManager, DataConnections.DataConnectionManager>();
    }
}
