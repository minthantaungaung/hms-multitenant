using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.OrgEntities
{
    public class StoreMaster:BaseEntity
    {
        [MaxLength(128)]
        [Required]
        public string Name { get; set; }
        [MaxLength(256)]
        public string Description { get; set; }
        [MaxLength(24)]
        [Required]
        public string ShortName { get; set; }

        public Guid DepartmentMasterId { get; set; }
        public Guid WardMasterId { get; set; }
        public Guid FacilityMasterId { get; set; }

        public FacilityMaster FacilityMaster { get; set; }
        public WardMaster WardMaster { get; set; }
        public DepartmentMaster DepartmentMaster { get; set; }
    }
}
