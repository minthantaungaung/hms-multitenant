using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.OrgEntities
{
    public class OrgSpecialtyMaster : BaseEntity
    {
        public Guid SpecialtyMasterId { get; set; }
        public Guid OrganizationMasterId { get; set; }
        public OrganizationMaster OrganizationMaster { get; set; }
        public SpecialtyMaster SpecialtyMaster { get; set; }
    }
}
