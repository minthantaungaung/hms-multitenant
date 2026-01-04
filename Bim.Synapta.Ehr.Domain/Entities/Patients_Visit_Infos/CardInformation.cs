using Bim.Synapta.Ehr.Domain.Entities;
using BIM.SynaptaEHR.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bim.Synapta.Ehr.Contracts.Constants.Enums;

namespace Bim.Synapta.Ehr.Domain.Entities.Patients_Visit_Infos
{
    public class CardInformation:BaseEntity
    {
        public Guid? PatientId { get; set; }
        public virtual PatientInformation? Patient { get; set; }
        [StringLength(24)]
        public string? Code { get; set; }

        public CardTypeEnum? Type { get; set; }
        [StringLength(24)]
        public string? TownshipCode { get; set; }

        public ResidencyCodeEnum? ResidencyCode { get; set; }

        [StringLength(28)]
        public string? No { get; set; }
        public Guid? CountryMasterId { get; set; }
        public virtual CountryMaster? IssuingCountry { get; set; }
        public DateTimeOffset? IssueDate { get; set; }
        public DateTimeOffset? ExpiryDate { get; set; }

        [StringLength(256)]
        public string? FrontUrl { get; set; }

        [StringLength(256)]
        public string? BackUrl { get; set; }
    }
}
