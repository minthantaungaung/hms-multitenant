using Bim.Synapta.Ehr.Domain.Entities.UnitMeasurement;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.DrugItems
{
    public class DrugItemBatchMaster:BaseEntity
    {
        public string BatchNo { get; set; }

        public int Count {  get; set; } 
       
        public DateTimeOffset InStockDate { get; set; }

        public DateTimeOffset PlannedUseByDate { get; set; }
        public DateTimeOffset ExpiryDate { get; set; }

        public Guid DrugItemMasterId { get; set; }
        public DrugItemMaster DrugItemMaster { get; set; }

        public Guid UnitMasterId { get; set; }
        public UnitMaster UnitMaster { get; set; }
        //public ICollection<DrugItemMaster> DrugItemMasters { get; set; } = new List<DrugItemMaster>(); // have one relation need to revise
        //public ICollection<UnitMaster> UnitMasters { get; set; } = new List<UnitMaster>();


    }
}
