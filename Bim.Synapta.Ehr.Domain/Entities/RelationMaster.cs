using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities
{
    public class RelationMaster:BaseEntity
    {
        [MaxLength(48)]
        [Required]
        public string Name { get; set; }
        [MaxLength(12)]
        [Required]
        public string ShortName { get; set; }
        [MaxLength(256)]
        public string Description { get; set; }
    }
}
