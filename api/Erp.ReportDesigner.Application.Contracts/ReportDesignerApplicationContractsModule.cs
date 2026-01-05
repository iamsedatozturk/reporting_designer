using Volo.Abp.Application;
using Volo.Abp.Modularity;

namespace Erp.ReportDesigner;

[DependsOn(
    typeof(ReportDesignerDomainSharedModule),
    typeof(AbpDddApplicationContractsModule)
)]
public class ReportDesignerApplicationContractsModule : AbpModule
{
}
