using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Resources.Models;

namespace Company.Resources.Core.DTO
{
    public class PlanSupplyDto
    {
        public int PlanSupplyId { get; set; }

        public int ResourceId { get; set; }

        public string ResourceName { get; set; } = string.Empty;

        public int Year { get; set; }

        public byte Quarter { get; set; }

        public decimal PlannedQty { get; set; }

    }
}
