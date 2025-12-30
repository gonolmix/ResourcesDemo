using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.Resources.Core.DTO
{
    public class ResourceAvailabilityDto
    {
        public int ResourceId { get; set; }
        public string ResourceName { get; set; }
        public int Year { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal Delivered { get; set; }
        public decimal Used { get; set; }
        public decimal Actual { get; set; }
    }

}
