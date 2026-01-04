using Bim.Synapta.Ehr.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bim.Synapta.Ehr.Domain.Entities.Patients_Visit_Infos
{
    public class PatientInformationNationalityMaster
    {
        public Guid PatientInformationId { get; set; }
        public Guid NationalityMasterId { get; set; }
        public PatientInformation PatientInformation { get; set; }
        public NationalityMaster NationalityMaster { get; set; }
    }
}
