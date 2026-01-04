using System;
using System.ComponentModel.DataAnnotations;

namespace Bim.Synapta.Ehr.Contracts.DTOs.UserMaster
{
    public class DeleteUserMasterDTO
    {
        [Required]
        public Guid Id { get; set; }

        public string UpdatedBy { get; set; }
    }
}

