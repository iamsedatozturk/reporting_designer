using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Volo.Abp;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;
using Erp.ReportDesigner.EntityFrameworkCore;

namespace Erp.ReportDesigner.HttpApi.Host;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(AbpAspNetCoreMvcModule),
    typeof(ReportDesignerApplicationModule),
    typeof(ReportDesignerEntityFrameworkCoreModule),
    typeof(ReportDesignerHttpApiModule)
)]
public class ReportDesignerHttpApiHostModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var services = context.Services;
        var configuration = services.GetConfiguration();

        Configure<AbpAspNetCoreMvcOptions>(options =>
        {
            options.ConventionalControllers.Create(typeof(ReportDesignerApplicationModule).Assembly);
        });

        // Swagger Configuration
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
            {
                Title = "Report Designer API",
                Version = "v1"
            });
            
            // DevExpress controller'larını Swagger'dan hariç tut
            options.DocInclusionPredicate((docName, apiDesc) =>
            {
                var controllerName = apiDesc.ActionDescriptor.RouteValues["controller"];
                return controllerName != "CustomQueryBuilder" 
                    && controllerName != "CustomReportDesigner" 
                    && controllerName != "CustomWebDocumentViewer";
            });
        });
    }

    public override void OnApplicationInitialization(ApplicationInitializationContext context)
    {
        var app = context.GetApplicationBuilder();
        var env = context.GetEnvironment();

        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        // Swagger
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "Report Designer API v1");
            options.RoutePrefix = "swagger";
        });

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseConfiguredEndpoints();
    }
}
