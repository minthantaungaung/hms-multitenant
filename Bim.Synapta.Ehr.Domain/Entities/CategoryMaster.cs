using Bim.Synapta.Ehr.Domain.Entities.UnitMeasurement;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities
{
    public class CategoryMaster:BaseEntity
    {
        [MaxLength(24)]
        [Required]
        public string Key { get; set; }

        [MaxLength(256)]
        public string Descriptionn { get; set; }

        public ICollection<UnitCategoryMaster> UnitCategoryMasters { get; set; }=new HashSet<UnitCategoryMaster>();
    }
}
