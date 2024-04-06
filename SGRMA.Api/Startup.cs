using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using SGRMA.Api.Utilitario.Email;
using SGRMA.IOC;
using DevExpress.AspNetCore;
using DevExpress.AspNetCore.Reporting;
using DevExpress.XtraReports.Web.Extensions;
using SGRMA.Api.Reports.Service;
using Microsoft.Extensions.Logging;
using System;
using SGRMA.Api.Reports.DevReport.ConvocacaoPCS;
using DevExpress.XtraReports.Security;
using SGRMA.Api.Reports;
using DevExpress.Security.Resources;
using SGRMA.IOC.Extensions;
using SGRMA.Api.Middleware;
using SGRMA.Model;
using Microsoft.AspNetCore.Server.Kestrel.Core;

namespace SGRMA.Api
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.InjectarDependencia(Configuration);
            GetConnection.Initialize(Configuration);
            services.AddIdentityServices(Configuration);

            services.Configure<EmailSettings>(Configuration.GetSection("EmailSettings"));
            services.AddControllers().AddJsonOptions(options => options.JsonSerializerOptions.PropertyNamingPolicy = null);
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "SGRMA", Version = "v1" });
                var securitySchema = new OpenApiSecurityScheme
                {
                    Description = "JWT Auth Bearer Scheme",
                    Name = "Authorisation",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                };

                c.AddSecurityDefinition("Bearer", securitySchema);

                var securityRequirement = new OpenApiSecurityRequirement
                {
                    {
                        securitySchema, new[] {"Bearer"}
                    }
                };

                c.AddSecurityRequirement(securityRequirement);
            });

            services.AddCors(options =>
            {
                options.AddPolicy("NovaPolitica", app =>
                {
                    app.WithOrigins("http://localhost:4200", "http://197.249.6.104:8062")
                        .AllowAnyHeader()
                        .AllowAnyMethod(); 
                    app.AllowAnyOrigin()
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });


            //services.ConfigureReportingServices(configurator =>
            //{
            //    configurator.ConfigureReportDesigner(designerConfigurator =>
            //    {
            //        designerConfigurator.RegisterDataSourceWizardConfigFileConnectionStringsProvider();
            //    });
            //    configurator.ConfigureWebDocumentViewer(viewerConfigurator =>
            //    {
            //        viewerConfigurator.UseCachedReportSourceBuilder();
            //    });
            //});

            

            services.ConfigureReportingServices(configurator => {
                configurator.ConfigureReportDesigner(designerConfigurator => {
                    designerConfigurator.RegisterDataSourceWizardConfigFileConnectionStringsProvider();
                    //designerConfigurator.RegisterObjectDataSourceWizardTypeProvider<ObjectDataSourceWizardCustomTypeProvider>();
                    //designerConfigurator.RegisterObjectDataSourceConstructorFilterService<CustomObjectDataSourceConstructorFilterService>();
                });
                configurator.ConfigureWebDocumentViewer(viewerConfigurator => {
                    viewerConfigurator.UseCachedReportSourceBuilder();
                });
            });
            
            services.AddControllersWithViews().AddNewtonsoftJson();
            services.AddDevExpressControls();
            services.AddScoped<ReportStorageWebExtension, CustomReportStorageWebExtension>();
            
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory)
        {
            var reportingLogger = loggerFactory.CreateLogger("DXReporting");
            DevExpress.XtraReports.Web.ClientControls.LoggerService.Initialize((exception, message) => {
                var logMessage = $"[{DateTime.Now}]: Exception occurred. Message: '{message}'. Exception Details:\r\n{exception}";
                reportingLogger.LogError(logMessage);
            });
            DevExpress.XtraReports.Configuration.Settings.Default.UserDesignerOptions.DataBindingMode = DevExpress.XtraReports.UI.DataBindingMode.Expressions;
           
            System.Net.ServicePointManager.SecurityProtocol |= System.Net.SecurityProtocolType.Tls12;


            DevExpress.Utils.DeserializationSettings.RegisterTrustedClass(typeof(EmployeeList)); 
            DevExpress.Utils.DeserializationSettings.RegisterTrustedClass(typeof(ManceboPcsList));
            DevExpress.Utils.DeserializationSettings.RegisterTrustedClass(typeof(ManceboPcs));
            ScriptPermissionManager.GlobalInstance = new ScriptPermissionManager(ExecutionMode.Unrestricted);


            //DevExpress.Utils.DeserializationSettings.EnableSafeDeserialization();


            //DevExpress.Utils.DeserializationSettings.RegisterTrustedAssembly("CustomAssembly, Version=x.x.x.x, Culture=neutral, PublicKeyToken=xxxxxxxxxxxxxxxx");
            //DevExpress.Utils.DeserializationSettings.RegisterTrustedAssembly(typeof(EmployeeList).Assembly);
            //DevExpress.Utils.DeserializationSettings.InvokeTrusted(() => {
            //    // Trusted deserialization.  
            //    // ASPxScheduler1.Storage.ImportFromICalendar(path);  
            //});

            //string dataPath = System.IO.Path.Combine(env.WebRootPath, "wwwroot\\Resources");

            // Set access rules to data
            string dataPath = System.IO.Path.Combine(env.WebRootPath, "Data");
            string dataPath2 = System.IO.Path.Combine(env.WebRootPath, "wwwroot\\Simbolo");
            AccessSettings.StaticResources.TrySetRules(DirectoryAccessRule.Allow(env.WebRootPath));
            AccessSettings.StaticResources.TrySetRules(DirectoryAccessRule.Allow(dataPath, dataPath2));

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "SGRMA.Api v1"));
            }
            else
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "SGRMA.Api v1"));
            }

            // Configure the HTTP request pipeline.
            app.UseMiddleware<ExceptionMiddleware>();
            app.UseCors("NovaPolitica");

            app.UseRouting();
            
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseDevExpressControls();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
        
    }
}
