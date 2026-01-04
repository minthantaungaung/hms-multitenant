using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Infrastructure.Persistence.Configurations.DbContexts.Master
{
    public class MasterDbContextFactory
    {
        private readonly DbContextOptions<MasterDbContext> _options;

        public MasterDbContextFactory(DbContextOptions<MasterDbContext> options)
        {
            _options = options;
        }

        public MasterDbContext CreateDbContext() => new MasterDbContext(_options);
    }
}
