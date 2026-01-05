using Microsoft.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Erp.ReportDesigner.Reports;
using Erp.ReportDesigner.DataConnections;

namespace Erp.ReportDesigner.EntityFrameworkCore;

public static class ReportDesignerDbContextModelCreatingExtensions
{
    public static void ConfigureReportDesigner(this ModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));

        builder.Entity<ReportItem>(b =>
        {
            b.ToTable(ReportDesignerConsts.DbTablePrefix + "Reports", ReportDesignerConsts.DbSchema);
            b.ConfigureByConvention();
            
            b.Property(x => x.Name).IsRequired().HasMaxLength(256);
            b.Property(x => x.DisplayName).IsRequired().HasMaxLength(256);
            b.Property(x => x.LayoutData).IsRequired();
        });

        builder.Entity<JsonDataConnectionDescription>(b =>
        {
            b.ToTable(ReportDesignerConsts.DbTablePrefix + "JsonDataConnections", ReportDesignerConsts.DbSchema);
            b.ConfigureByConvention();
            
            b.Property(x => x.Name).IsRequired().HasMaxLength(256);
            b.Property(x => x.DisplayName).IsRequired().HasMaxLength(256);
            b.Property(x => x.ConnectionString).IsRequired().HasMaxLength(2048);
        });

        builder.Entity<SqlDataConnectionDescription>(b =>
        {
            b.ToTable(ReportDesignerConsts.DbTablePrefix + "SqlDataConnections", ReportDesignerConsts.DbSchema);
            b.ConfigureByConvention();
            
            b.Property(x => x.Name).IsRequired().HasMaxLength(256);
            b.Property(x => x.DisplayName).IsRequired().HasMaxLength(256);
            b.Property(x => x.ConnectionString).IsRequired().HasMaxLength(2048);
        });
    }
}
