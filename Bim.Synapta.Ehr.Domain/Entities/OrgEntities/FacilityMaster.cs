using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.OrgEntities
{
    public class FacilityMaster:BaseEntity
    {
        [MaxLength(128)]
        [Required]
        public string Name { get; set; }
        [MaxLength(256)]
        public string Description { get; set; }
        [MaxLength(24)]
        [Required]
        public string ShortName { get; set; }

        [MaxLength(3)]
        [Required]
        public string Code { get; set; }//unique

        public Guid OrganizationMasterId { get; set; }

        public OrganizationMaster OrganizationMaster { get; set; }

        public ICollection<OPDRoomMaster> OPDRoomMasters { get; set; }= new List<OPDRoomMaster>();
        public ICollection<DepartmentMaster> DepartmentMasters { get; set; } = new List<DepartmentMaster>();
        public ICollection<WardMaster> WardMasters { get; set; } = new List<WardMaster>();
        public ICollection<StoreMaster> StoreMasters { get; set; } = new List<StoreMaster>();
    }
}
