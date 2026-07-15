using AdvisorPro.Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvisorPro.Core.DTO.Clients
{
    //Create
    public class CreateClientDto
    {

        //Client details
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Phone { get; set; }


        //investment
        [Required]
        public string RiskLevel { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? InvestmentPreferences { get; set; }
    }
}
