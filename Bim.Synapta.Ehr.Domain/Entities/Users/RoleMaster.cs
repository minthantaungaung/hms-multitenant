using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.Users
{
    public class RoleMaster:BaseEntity
    {
        public string Name { get; set; } //unique
        public virtual ICollection<UserRoleMaster> UserRoleMasters { get; set; } = new HashSet<UserRoleMaster>();
        public virtual ICollection<RolePermissionMaster> RolePermissionMasters { get; set; } = new HashSet<RolePermissionMaster>();

    }
}
