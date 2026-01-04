using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.UnitMeasurement
{
    public class UnitConversionMaster:BaseEntity
    {
        public Guid UnitMaster_A_Id { get; set; }
        public UnitMaster UnitA { get; set; }

        public Guid UnitMaster_B_Id { get; set; }
        public UnitMaster UnitB { get; set; }
    }
}
