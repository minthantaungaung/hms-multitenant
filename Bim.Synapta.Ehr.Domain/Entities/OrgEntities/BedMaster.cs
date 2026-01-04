using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.OrgEntities
{
    public class BedMaster:BaseEntity
    {
        [MaxLength(24)]
        [Required]
        public string No { get; set; }//unique
        [MaxLength(256)]
        public string Description { get; set; }

        public Guid WardMasterId { get; set; }
        public WardMaster WardMaster { get; set; }

    }
}
