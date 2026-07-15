using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvisorPro.Core.DTO.Clients
{
    //Read - All
    public class ClientListItemDto
    {
        public Guid Id { get; set; }


        public string Name { get; set; } = string.Empty;
        public string Email {  get; set; } = string.Empty;
        public string? Phone {  get; set; }
        public string RiskLevel { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
