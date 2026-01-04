using Bim.Synapta.Ehr.Domain.Entities;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.DrugItems
{
    public class DrugGenericMaster:BaseEntity
    {
        [MaxLength(128)]
        public string Name { get; set; }
        [MaxLength(128)]
        public string ChemicalName { get; set; }

        public bool IsHighAlert { get; set; } = false;

        public List<string> CimCodes { get; set; } = new();

        [MaxLength(256)]
        public string Description { get; set; }
        public ICollection<DrugCompositionMaster> DrugCompositionMasters { get; set; }=new List<DrugCompositionMaster>();

        public Guid? CimsMasterId { get; set; }
        public CimsMaster? CimsMaster { get; set; }
    }
}
