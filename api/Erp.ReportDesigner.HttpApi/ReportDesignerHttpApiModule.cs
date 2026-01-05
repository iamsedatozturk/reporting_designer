using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Modularity;

namespace Erp.ReportDesigner;

[DependsOn(
    typeof(ReportDesignerApplicationContractsModule),
    typeof(AbpAspNetCoreMvcModule)
)]
public class ReportDesignerHttpApiModule : AbpModule
{
}
