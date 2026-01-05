using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;
using Erp.ReportDesigner.Reports;
using Erp.ReportDesigner.DataConnections;

namespace Erp.ReportDesigner.EntityFrameworkCore;

[ConnectionStringName("Default")]
public class ReportDesignerDbContext : AbpDbContext<ReportDesignerDbContext>
{
    public DbSet<ReportItem> Reports { get; set; }
    public DbSet<JsonDataConnectionDescription> JsonDataConnections { get; set; }
    public DbSet<SqlDataConnectionDescription> SqlDataConnections { get; set; }

    public ReportDesignerDbContext(DbContextOptions<ReportDesignerDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureReportDesigner();
    }
}
