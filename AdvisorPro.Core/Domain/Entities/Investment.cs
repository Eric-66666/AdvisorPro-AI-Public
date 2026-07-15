using AdvisorPro.Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvisorPro.Core.Domain.Entities
{
    public class Investment
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid ClientId { get; set; }
        public Client Client { get; set; } = null!;



        [Required]
        public AssetType AssetType { get; set; }

        [Required]
        [MaxLength(50)]
        public string Symbol { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,4)")]
        public decimal Units { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal AveragePrice { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal CurrentPrice { get; set; }



        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


        //Read-only computed properties
        [NotMapped]
        public decimal PositionValue => Units * CurrentPrice;
        [NotMapped]
        public decimal ProfitLoss => (CurrentPrice - AveragePrice) * Units;
    }
}
