using DevExpress.AspNetCore.Reporting.ReportDesigner;
using DevExpress.AspNetCore.Reporting.ReportDesigner.Native.Services;
using DevExpress.DataAccess.Sql;
using DevExpress.XtraReports.Web.ReportDesigner;
using DevExpress.XtraReports.Web.ReportDesigner.Services;
using Microsoft.AspNetCore.Mvc;

namespace Erp.ReportDesigner.Controllers;

public class CustomReportDesignerController : ReportDesignerController
{
    public CustomReportDesignerController(IReportDesignerMvcControllerService controllerService) 
        : base(controllerService)
    {
    }

    [HttpPost("[action]")]
    public IActionResult GetDesignerModel(
        [FromForm] string reportUrl, 
        [FromServices] IReportDesignerModelBuilder designerModelBuilder, 
        [FromForm] ReportDesignerSettingsBase designerModelSettings)
    {
        var ds = new SqlDataSource("NWindConnectionString");

        SelectQuery query = SelectQueryFluentBuilder
            .AddTable("Products")
            .SelectAllColumnsFromTable()
            .Build("Products");
        ds.Queries.Add(query);
        ds.RebuildResultSchema();

        var designerModel = designerModelBuilder.Report(reportUrl)
            .DataSources(dataSources =>
            {
                dataSources.Add("Northwind", ds);
            })
            .BuildModel();
            
        designerModel.Assign(designerModelSettings);
        
        return DesignerModel(designerModel);
    }
}
