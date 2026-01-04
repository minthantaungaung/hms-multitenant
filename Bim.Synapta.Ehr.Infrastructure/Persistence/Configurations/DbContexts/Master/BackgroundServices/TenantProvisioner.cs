using Bim.Synapta.Ehr.Application.Interfaces;
using Bim.Synapta.Ehr.Domain.Entities.Master;
using Bim.Synapta.Ehr.Infrastructure.Persistence.Configurations.DbContexts.Emr;
using Bim.Synapta.Ehr.Infrastructure.Persistence.Configurations.DbContexts.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Infrastructure.Persistence.Configurations.DbContexts.Master.BackgroundServices
{
   
    public sealed class TenantProvisioner : ITenantProvisioner
    {
        private readonly DbContextOptions<MasterDbContext> _options;
        private readonly ILogger<TenantProvisioner> _logger;

        public TenantProvisioner(
            ILogger<TenantProvisioner> logger, DbContextOptions<MasterDbContext> options)
        {
            _logger = logger;
            _options = options;
        }

        public async Task ProvisionAsync(Tenant tenant, CancellationToken ct)
        {
            using var context = new MasterDbContext(_options);
            var builder = new Npgsql.NpgsqlConnectionStringBuilder(context.Database.GetConnectionString())
            {
                Database = tenant.DbName
            };
            tenant.DbConnectionString = builder.ConnectionString;
            
            await CreateDatabaseAsync(tenant.DbName, ct);
            await ApplyMigrationsAsync(tenant.DbConnectionString, ct);
            await SeedAsync(tenant.DbConnectionString, ct);
        }

        private async Task CreateDatabaseAsync(string dbName, CancellationToken ct)
        {

            await using var context = new MasterDbContext(_options);

            var conn = context.Database.GetDbConnection();
            await conn.OpenAsync(ct);

            await using var cmd = conn.CreateCommand();

            cmd.CommandText = $@"SELECT 1 FROM pg_database WHERE datname = '{dbName}'";
            var exists = await cmd.ExecuteScalarAsync(ct);
            if (exists != null) return;

            cmd.CommandText = $@"CREATE DATABASE ""{dbName}"";";
            await cmd.ExecuteNonQueryAsync(ct);
        }


        private async Task ApplyMigrationsAsync(
            string connString,
            CancellationToken ct)
        {
            var options = new DbContextOptionsBuilder<TenantDbContext>()
                .UseNpgsql(connString)
                .Options;

            using var db = new TenantDbContext(options);
            await db.Database.MigrateAsync(ct);
        }

        private async Task SeedAsync(
            string connString,
            CancellationToken ct)
        {
            var options = new DbContextOptionsBuilder<TenantDbContext>()
                .UseNpgsql(connString)
                .Options;

            using var db = new TenantDbContext(options);


            await db.SaveChangesAsync(ct);

        }
    }

}
