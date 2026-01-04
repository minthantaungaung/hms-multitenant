using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Bim.Synapta.Ehr.Infrastructure.Persistence.Configurations.DbContexts.Emr
{
    public class TenantDbContextDesignTimeFactory : IDesignTimeDbContextFactory<TenantDbContext>
    {
        public TenantDbContext CreateDbContext(string[] args)
        {
            // For design-time migrations, use a connection string from environment variable
            // or provide a default. The actual tenant database will be created at runtime.
            // You can override this by setting the TENANT_DB_CONNECTION_STRING environment variable
            var connectionString = Environment.GetEnvironmentVariable("TENANT_DB_CONNECTION_STRING")
                ?? "Host=localhost;Port=5432;Database=TenantDb_Template;Username=postgres;Password=mysecretpassword;";

            var optionsBuilder = new DbContextOptionsBuilder<TenantDbContext>();
            optionsBuilder.UseNpgsql(connectionString);

            return new TenantDbContext(optionsBuilder.Options);
        }
    }
}

