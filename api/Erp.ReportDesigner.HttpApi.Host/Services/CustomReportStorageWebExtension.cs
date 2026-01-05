using System.Collections.Generic;
using System.IO;
using System.Linq;
using DevExpress.XtraReports.UI;
using Erp.ReportDesigner.EntityFrameworkCore;
using Erp.ReportDesigner.HttpApi.Host.PredefinedReports;

namespace Erp.ReportDesigner.HttpApi.Host.Services;

public class CustomReportStorageWebExtension : DevExpress.XtraReports.Web.Extensions.ReportStorageWebExtension
{
    protected ReportDesignerDbContext DbContext { get; set; }
    
    public CustomReportStorageWebExtension(ReportDesignerDbContext dbContext)
    {
        this.DbContext = dbContext;
    }

    public override bool CanSetData(string url)
    {
        return true;
    }

    public override bool IsValidUrl(string url)
    {
        return true;
    }

    public override byte[] GetData(string url)
    {
        var reportData = DbContext.Reports.FirstOrDefault(x => x.Name == url);
        if (reportData != null)
            return reportData.LayoutData;

        if (ReportsFactory.Reports.ContainsKey(url))
        {
            using var ms = new MemoryStream();
            using XtraReport report = ReportsFactory.Reports[url]();
            report.SaveLayoutToXml(ms);
            return ms.ToArray();
        }
        throw new DevExpress.XtraReports.Web.ClientControls.FaultException(string.Format("Could not find report '{0}'.", url));
    }

    public override Dictionary<string, string> GetUrls()
    {
        return DbContext.Reports
            .ToList()
            .Select(x => x.Name)
            .Union(ReportsFactory.Reports.Select(x => x.Key))
            .ToDictionary<string, string>(x => x);
    }

    public override void SetData(XtraReport report, string url)
    {
        using var stream = new MemoryStream();
        report.SaveLayoutToXml(stream);
        var reportData = DbContext.Reports.FirstOrDefault(x => x.Name == url);
        if (reportData == null)
        {
            DbContext.Reports.Add(new Reports.ReportItem { Name = url, LayoutData = stream.ToArray() });
        }
        else
        {
            reportData.LayoutData = stream.ToArray();
        }
        DbContext.SaveChanges();
    }

    public override string SetNewData(XtraReport report, string defaultUrl)
    {
        SetData(report, defaultUrl);
        return defaultUrl;
    }
}
