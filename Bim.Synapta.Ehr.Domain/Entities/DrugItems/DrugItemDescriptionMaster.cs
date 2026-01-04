using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.DrugItems
{
    public class DrugItemDescriptionMaster:BaseEntity
    {
        public string Description { get; set; }
        public Guid DrugItemMasterId { get; set; }
        public DrugItemMaster DrugItemMaster { get; set; }
    }
}
