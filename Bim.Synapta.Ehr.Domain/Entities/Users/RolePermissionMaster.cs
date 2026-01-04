using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.Users
{
    public class RolePermissionMaster
    {
        public Guid RoleMasterId { get; set; }
        public RoleMaster RoleMaster { get; set; }
        public Guid PermissionMasterId { get; set; }
        public PermissionMaster PermissionMaster { get; set; }
    }
}
