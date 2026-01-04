using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities
{
    public class CountryMaster:BaseEntity
    {
        [MaxLength(48)]
        [Required]
        public string Name { get; set; }
        [MaxLength(256)]
        public string Description { get; set; }
        [MaxLength(8)]
        [Required]
        public string Code { get; set; }
        public virtual ICollection<StateMaster> StateMasters { get; set; }
        public virtual ICollection<DistrictMaster> DistrictMasters { get; set; }
        public virtual ICollection<CityMaster> CityMasters { get; set; }
        public virtual ICollection<TownshipMaster> TownshipMasters { get; set; }
        public virtual ICollection<NationalityMaster> NationalityMasters { get; set; }
    }
}
