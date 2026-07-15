using AdvisorPro.Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvisorPro.Core.Domain.Entities
{
    public class Client
    {
        [Key]
        public Guid Id {  get; set; }

        //The advisor in charge of this client
        [Required]
        public Guid AdvisorId { get; set; }


        //Client details
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Phone {  get; set; }


        //investment
        [Required]
        public RiskLevel RiskLevel { get; set; }

        [MaxLength(1000)]
        public string? InvestmentPreferences { get; set; }

        
        //system
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        
        public ICollection<Investment>  Investments { get; set; } = new List<Investment>();
    }
}
