using System;
using System.IO;
using DevExpress.AspNetCore;
using DevExpress.AspNetCore.Reporting;
using DevExpress.Security.Resources;
using DevExpress.XtraReports.Web.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Volo.Abp;
using Erp.ReportDesigner.HttpApi.Host.Services;

namespace Erp.ReportDesigner.HttpApi.Host;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        AppDomain.CurrentDomain.SetData("DataDirectory", builder.Environment.ContentRootPath);
        
        builder.Host.UseAutofac();
        builder.Services.AddApplication<ReportDesignerHttpApiHostModule>();

        // DevExpress Reporting Services
        builder.Services.AddDevExpressControls();
        builder.Services.AddScoped<ReportStorageWebExtension, CustomReportStorageWebExtension>();
        builder.Services.AddMvc();
        
        builder.Services.ConfigureReportingServices(configurator =>
        {
            if (builder.Environment.IsDevelopment())
                configurator.UseDevelopmentMode();

            configurator.ConfigureReportDesigner(designerConfigurator =>
            {
                designerConfigurator.RegisterDataSourceWizardConnectionStringsProvider<CustomSqlDataSourceWizardConnectionStringsProvider>();
                designerConfigurator.RegisterDataSourceWizardJsonConnectionStorage<CustomDataSourceWizardJsonDataConnectionStorage>(true);
            });
            
            configurator.ConfigureWebDocumentViewer(viewerConfigurator =>
            {
                viewerConfigurator.UseCachedReportSourceBuilder();
                viewerConfigurator.RegisterJsonDataConnectionProviderFactory<CustomJsonDataConnectionProviderFactory>();
                viewerConfigurator.RegisterConnectionProviderFactory<CustomSqlDataConnectionProviderFactory>();
            });
        });

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowCorsPolicy", builder =>
            {
                builder.SetIsOriginAllowed(origin => new Uri(origin).Host == "localhost");
                builder.AllowAnyHeader();
                builder.AllowAnyMethod();
            });
        });

        var app = builder.Build();

        // Initialize database
        using (var scope = app.Services.CreateScope())
        {
            var services = scope.ServiceProvider;
            var dbContext = services.GetRequiredService<ReportDesigner.EntityFrameworkCore.ReportDesignerDbContext>();
            dbContext.Database.EnsureCreated();
        }
        
        // TODO: Initialize data connections - currently disabled due to context disposal issues
        // using (var scope = app.Services.CreateScope())
        // {
        //     var dataConnectionManager = scope.ServiceProvider.GetRequiredService<ReportDesigner.DataConnections.IDataConnectionManager>();
        //     dataConnectionManager.InitializeDatabaseAsync().Wait();
        // }

        // DevExpress Security Settings
        var contentDirectoryAllowRule = DirectoryAccessRule.Allow(
            new DirectoryInfo(Path.Combine(app.Environment.ContentRootPath, "Content")).FullName);
        AccessSettings.ReportingSpecificResources.TrySetRules(contentDirectoryAllowRule, UrlAccessRule.Allow());
        DevExpress.XtraReports.Configuration.Settings.Default.UserDesignerOptions.DataBindingMode = 
            DevExpress.XtraReports.UI.DataBindingMode.Expressions;

        app.UseCors("AllowCorsPolicy");
        app.UseDevExpressControls();
        System.Net.ServicePointManager.SecurityProtocol |= System.Net.SecurityProtocolType.Tls12;

        app.InitializeApplication();
        
        // Development ortamında Swagger'ı aç
        if (app.Environment.IsDevelopment())
        {
            var urlsOpened = false;
            app.Lifetime.ApplicationStarted.Register(() =>
            {
                if (!urlsOpened)
                {
                    urlsOpened = true;
                    var url = app.Urls.FirstOrDefault() ?? "http://localhost:5000";
                    var swaggerUrl = $"{url}/swagger";
                    try
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = swaggerUrl,
                            UseShellExecute = true
                        });
                    }
                    catch { }
                }
            });
        }
        
        app.Run();
    }
}
