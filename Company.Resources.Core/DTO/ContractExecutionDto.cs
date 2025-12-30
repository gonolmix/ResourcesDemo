using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.Resources.Core.DTO
{
    public class ContractExecutionDto
    {
        public int ContractId { get; set; }
        public string ContractNumber { get; set; }
        public int ResourceId { get; set; }
        public string ResourceName { get; set; }
        public decimal Planned { get; set; }
        public decimal Delivered { get; set; }
        public decimal? ExecutionRate { get; set; }
    }

}
