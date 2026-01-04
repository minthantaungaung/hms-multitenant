using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.Users
{
    public class UserRoleMaster
    {
        public Guid UserMasterId { get; set; }
        public UserMaster UserMaster { get; set; }
        public Guid RoleMasterId { get; set; }
        public RoleMaster RoleMaster { get; set; }
    }
}
