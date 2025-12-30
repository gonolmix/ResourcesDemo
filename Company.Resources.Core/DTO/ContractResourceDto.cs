using Resources.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.Resources.Core.DTO
{
    public class ContractResourceDto
    {
        public int ContractResourceId { get; set; }

        public int ContractId { get; set; }

        public string ContractNumber { get; set; } = string.Empty;

        public int ResourceId { get; set; }

        public string ResourceName { get; set; } = string.Empty;

        public decimal Qty { get; set; }

    }
}
