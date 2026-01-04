using Audit.Core;
using Bim.Synapta.Ehr.Application.Features.TenantService.Commands;
using Bim.Synapta.Ehr.Application.Interfaces;
using Bim.Synapta.Ehr.Infrastructure.Persistence.Configurations.Audit;
using Bim.Synapta.Ehr.Infrastructure.Persistence.Configurations.DbContexts.Emr;
using Bim.Synapta.Ehr.Infrastructure.Persistence.Configurations.DbContexts.Master;
using Bim.Synapta.Ehr.Infrastructure.Persistence.Configurations.DbContexts.Master.BackgroundServices;
using Bim.Synapta.Ehr.Infrastructure.Repositories;
using Bim.Synapta.Ehr.Infrastructure.Services.TenantService;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Threading.RateLimiting;

namespace Bim.Synapta.Ehr.Api.Utilities.Extensions
{
    public static class ServiceExtensions
    {
        public static void ConfigureServiceCollections(this IServiceCollection services)
        {

            // make HttpContext available for audit logging
            services.AddHttpContextAccessor();

            //services.AddSingleton<ILoggerManager, LoggerManager>();

            // Register open generic repository
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            services.AddScoped<ITenantProvisioner, TenantProvisioner>();
            services.AddSingleton<ITenantProvisioningService, TenantProvisioningService>();
            //services.AddHostedService<TenantProvisioningBackgroundService>();

        }
        public static void ConfigureMediateR(this IServiceCollection services)
        {
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateTenantCommand).Assembly));
        }
        public static void ConfigureNSwag(this IServiceCollection services)
        {
            services.AddOpenApiDocument(config =>
            {
                config.Title = "SynaptaEHR API";
                config.Version = "v1";

                // Add JWT Bearer Authentication
                config.AddSecurity("Bearer", new NSwag.OpenApiSecurityScheme
                {
                    Type = NSwag.OpenApiSecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    Name = "Authorization",
                    In = NSwag.OpenApiSecurityApiKeyLocation.Header,
                    Description = "Enter your valid JWT token.\r\n\r\nExample: \"Bearer eyJhbGci...\""
                });

                config.OperationProcessors.Add(
                    new NSwag.Generation.Processors.Security.AspNetCoreOperationSecurityScopeProcessor("Bearer"));
            });

        }
        public static void ConfigureDbContext(this IServiceCollection services, IConfiguration configuration)
        {
            var provider = configuration["DatabaseProvider"];
            var conn = configuration.GetConnectionString(provider!);
            var masterConn = configuration.GetConnectionString("EmrMasterDb");

            services.AddDbContext<TenantDbContext>(options =>
            {
                switch (provider)
                {
                    case "SqlServer":
                        options.UseSqlServer(conn, x =>
                            x.MigrationsAssembly("BIM.SynaptaEHR.Infrastructure")
                             .MigrationsHistoryTable("__EFMigrationsHistory", "dbo"));
                        break;

                  

                    case "Postgres":
                        options.UseNpgsql(conn, x =>
                            x.MigrationsAssembly("Bim.Synapta.Ehr.Infrastructure")
                             .MigrationsHistoryTable("__EFMigrationsHistory", "public"));
                        break;
                }
            });

            services.AddDbContext<MasterDbContext>(options => options.UseNpgsql(masterConn));
        }
        public static void ConfigureAuditlog(this IServiceCollection services, IConfiguration configuration)
        {
            var sp = services.BuildServiceProvider();
            var httpAccessor = sp.GetService<IHttpContextAccessor>();
            var userId = httpAccessor?.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            Audit.Core.Configuration.Setup()
            .UseEntityFramework(config => config
                .AuditTypeMapper(t => typeof(AuditLog))
                .AuditEntityAction<AuditLog>((ev, entry, auditLog) =>
                {
                    auditLog.TableName = entry.Table;
                    auditLog.Action = entry.Action;
                    auditLog.PrimaryKey = entry.PrimaryKey.First().Value.ToString() ?? string.Empty;
                    auditLog.Data = entry.ToJson();
                    auditLog.Timestamp = DateTime.UtcNow;
                    auditLog.UserId = userId;
                })
            );

        }
        public static void ConfigureCors(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy", builder =>
                    builder.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .WithExposedHeaders("X-Pagination"));
            });
        }
        public static void ConfigureAuth(this IServiceCollection services, IConfiguration configuration)
        {

            //var tokenEndpoint = configuration["WSO2:TokenEndpoint"] ?? configuration["WSO2:Authority"];
            //var authority = configuration["WSO2:Authority"]
            //                ?? (tokenEndpoint != null ? tokenEndpoint.Split(new[] { "/oauth2" }, StringSplitOptions.None)[0] : null);
            //var audience = configuration["WSO2:Audience"] ?? configuration["JWT:Audience"] ?? configuration["WSO2:ClientId"];

            //services.AddAuthentication(options =>
            //{
            //    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            //    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            //}).AddJwtBearer(options =>
            //{
            //    if (!string.IsNullOrEmpty(authority)) options.Authority = authority;
            //    if (!string.IsNullOrEmpty(audience)) options.Audience = audience;

            //    options.TokenValidationParameters = new TokenValidationParameters
            //    {
            //        ValidateIssuer = true,
            //        ValidateAudience = true,
            //        ValidateLifetime = true,
            //        ValidateIssuerSigningKey = false,
            //        ValidIssuer = authority,
            //        ValidAudience = audience,
            //    };

            //    options.BackchannelHttpHandler = new HttpClientHandler
            //    {
            //        ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            //    };
            //    options.Events = new JwtBearerEvents
            //    {
            //        OnTokenValidated = async context =>
            //        {
            //            var http = context.HttpContext;

            //            // Dependency injection
            //            var wso2Authservice = http.RequestServices.GetRequiredService<Wso2AuthService>();
            //            var wso2RoleService = http.RequestServices.GetRequiredService<Wso2RoleService>();

            //            var auth = context.Request.Headers.Authorization.ToString();

            //            if (string.IsNullOrEmpty(auth) || !auth.StartsWith("Bearer "))
            //            {
            //                context.Response.StatusCode = 401;
            //                await Task.CompletedTask;

            //            }
            //            var accessToken = auth?.StartsWith("Bearer ") == true
            //                ? auth.Substring("Bearer ".Length)
            //                : null;
            //            // 1. Call WSO2 UserInfo
            //            var userInfo = await wso2Authservice.GetUserInfoAsync(accessToken);
            //            var permissions = await wso2RoleService.GetRoleIdByNameAsync(userInfo.Role);
            //            var roleClaims = userInfo.Role
            //            .Where(p => !string.IsNullOrWhiteSpace(p))
            //            .Select(p => new Claim(ClaimTypes.Role, p!))
            //            .ToList();
            //            if (roleClaims.Any())
            //            {
            //                var identity = new ClaimsIdentity(roleClaims);
            //                context.Principal!.AddIdentity(identity);
            //            }
            //            var permissionClaims = permissions
            //            .Where(p => !string.IsNullOrWhiteSpace(p))
            //            .Select(p => new Claim("permission", p!))
            //            .ToList();

            //            if (permissionClaims.Any())
            //            {
            //                var identity = new ClaimsIdentity(permissionClaims);
            //                context.Principal!.AddIdentity(identity);
            //            }
            //        }
            //    };

            //});

        }
        public static void ConfigureAuthV2(this IServiceCollection services, IConfiguration config)
        {
            // Resolve settings cleanly
            //var tokenEndpoint = config["WSO2:TokenEndpoint"];
            //var authority = config["WSO2:Authority"]
            //                ?? tokenEndpoint?.Split("/oauth2")?.FirstOrDefault();

            //var audience = config["WSO2:Audience"]
            //               ?? config["JWT:Audience"]
            //               ?? config["WSO2:ClientId"];

            //services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            //    .AddJwtBearer(options =>
            //    {
            //        options.Authority = authority;
            //        options.Audience = audience;

            //        options.TokenValidationParameters = new TokenValidationParameters
            //        {
            //            ValidateIssuer = true,
            //            ValidateAudience = true,
            //            ValidateLifetime = true,
            //            ValidateIssuerSigningKey = false,
            //            ValidIssuer = authority,
            //            ValidAudience = audience,
            //        };

            //        // Cert bypass (dev only)
            //        options.BackchannelHttpHandler = new HttpClientHandler
            //        {
            //            ServerCertificateCustomValidationCallback =
            //                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            //        };

            //        options.Events = new JwtBearerEvents
            //        {
            //            OnTokenValidated = async context =>
            //            {
            //                var enricher = context.HttpContext.RequestServices.GetRequiredService<IClaimsEnricher>();
            //                await enricher.EnrichAsync(context);
            //            }
            //        };
            //    });
        }
        public static void ConfigureRedis(this IServiceCollection services, IConfiguration configuration)
        {
            //var redisSettings = new RedisSetting();
            //configuration.Bind("RedisSetting", redisSettings);
            //var redisConnectionString = configuration.GetConnectionString("Redis");

            //services.AddStackExchangeRedisCache(options =>
            //{
            //    options.Configuration = redisSettings.Configuration;
            //    options.InstanceName = redisSettings.InstanceName;
            //});

            //var redis = ConnectionMultiplexer.Connect(redisSettings.Configuration);
            //services.AddSingleton<IConnectionMultiplexer>(redis);
        }

    }
}
