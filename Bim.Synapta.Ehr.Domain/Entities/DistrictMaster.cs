using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities
{
    public class DistrictMaster:BaseEntity
    {

        [MaxLength(48)]
        [Required]
        public string Name { get; set; }
        [MaxLength(256)]

        public string Description { get; set; }
        [MaxLength(8)]
        [Required]
        public string Code { get; set; }
        public Guid CountryMasterId { get; set; }

        public Guid StateMasterId { get; set; }
        public virtual ICollection<CityMaster> CityMasters { get; set; }=new List<CityMaster>();
        public virtual CountryMaster CountryMaster { get; set; }

        public virtual StateMaster StateMaster { get; set; }
        public virtual ICollection<TownshipMaster> TownshipMasters { get; set; } = new List<TownshipMaster>();
    }
}
