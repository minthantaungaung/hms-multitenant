using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Helpers
{
    public static class ModelBuilderExtensions
    {
        public static void ApplyCaseSensitiveCollation<TEntity>(
       this ModelBuilder modelBuilder,
       string providerName,
       Expression<Func<TEntity, string>> propertyExpression)
       where TEntity : class
        {
            var entity = modelBuilder.Entity<TEntity>();

            switch (providerName)
            {
                case "Microsoft.EntityFrameworkCore.SqlServer":
                    entity.Property(propertyExpression)
                          .UseCollation("SQL_Latin1_General_CP1_CS_AS");
                    break;

                case "Pomelo.EntityFrameworkCore.MySql":
                case "Devart.Data.MySql.EFCore":
                    entity.Property(propertyExpression)
                          .UseCollation("utf8mb4_bin");
                    break;

                case "Npgsql.EntityFrameworkCore.PostgreSQL":
                    // PostgreSQL: already case-sensitive, no action
                    break;

                case "Microsoft.EntityFrameworkCore.Sqlite":
                    entity.Property(propertyExpression)
                          .UseCollation("binary");
                    break;

                default:
                    throw new NotSupportedException($"Provider {providerName} is not supported for case-sensitive collation setup.");
            }
        }
    }
}
