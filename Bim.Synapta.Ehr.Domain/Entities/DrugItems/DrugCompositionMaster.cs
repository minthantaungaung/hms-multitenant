using Bim.Synapta.Ehr.Domain.Entities.UnitMeasurement;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.DrugItems
{
    public class DrugCompositionMaster:BaseEntity
    {
       
        public Guid DrugItemMasterId { get; set; }
        public DrugItemMaster DrugItemMaster { get; set; }

        public Guid DrugGenericMasterId { get; set; }
        public DrugGenericMaster DrugGenericMaster { get; set; }

        public Guid UnitMasterId { get; set; }
        public UnitMaster UnitMaster { get; set; }
        public int Strenght { get; set; }
        public string Description { get; set; }
    }
}
