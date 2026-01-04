using Bim.Synapta.Ehr.Domain.Entities.DrugItems;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities
{
    public class CimsMaster:BaseEntity
    {
        [MaxLength(64)]
        public string Name { get; set; }
        public string Code { get; set; }

        [MaxLength(256)]
        public string Description { get; set; }

        public ICollection<DrugGenericMaster> DrugGenericMasters { get; set; }
    }
}
