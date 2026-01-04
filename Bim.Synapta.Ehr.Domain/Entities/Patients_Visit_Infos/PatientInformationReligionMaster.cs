using Bim.Synapta.Ehr.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.Patients_Visit_Infos
{
    public class PatientInformationReligionMaster
    {
        public Guid PatientInformationId { get; set; }
        public Guid ReligionMasterId { get; set; }
        public PatientInformation PatientInformation { get; set; }
        public ReligionMaster ReligionMaster { get; set; }
    }
}
