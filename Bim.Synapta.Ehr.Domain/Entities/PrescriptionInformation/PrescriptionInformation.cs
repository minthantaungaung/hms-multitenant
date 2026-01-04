using Bim.Synapta.Ehr.Domain.Entities.DrugItems;
using Bim.Synapta.Ehr.Domain.Entities.Patients_Visit_Infos;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bim.Synapta.Ehr.Contracts.Constants.Enums;

namespace Bim.Synapta.Ehr.Domain.Entities.PrescriptionInformations
{
    public class PrescriptionInformation : BaseEntity
    {
        public Guid? VisitInformationId { get; set; }
        public virtual VisitInformation? VisitInformation { get; set; }

        public PrescriptionItemRoleEnum? Role { get; set; }

        public Guid? DrugItemMasterId { get; set; }
        public virtual DrugItemMaster? DrugItemMaster { get; set; }
        public bool AfterTestDose { get; set; } = false;

        [StringLength(1024)]
        public string? Remark { get; set; }

        public bool AllowSubstitution { get; set; } = false;

        public DateTimeOffset? StartDate { get; set; }

        public DateTimeOffset? EndDate { get; set; }

        public bool IsStopped { get; set; }

        public DateTimeOffset? StopDate { get; set; }

        [StringLength(256)]
        public string? StopRemark { get; set; }

        public MedicationOrderTypeEnum? OrderType { get; set; }

        public PrescriptionTypeEnum? Type { get; set; }
        public virtual ICollection<PrescriptionInformation> PriorItems { get; set; } = new HashSet<PrescriptionInformation>();
        public virtual ICollection<PrescriptionInformation> SubsequentItems { get; set; } = new HashSet<PrescriptionInformation>();
        public virtual ICollection<PrescriptionInformation> LinkedItems { get; set; } = new HashSet<PrescriptionInformation>();
        public virtual ICollection<PrescriptionExtensionInformation> Extensions { get; set; } = new HashSet<PrescriptionExtensionInformation>();
        public virtual ICollection<PrescriptionDataInformation> PrescriptionDataInformation { get; set; } = new List<PrescriptionDataInformation>();
        public virtual ICollection<PrescriptionExtensionInformation> PrescriptionExtensions { get; set; } = new List<PrescriptionExtensionInformation>();

    }
}
