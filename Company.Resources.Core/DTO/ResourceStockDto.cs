using Resources.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.Resources.Core.DTO
{
    public class ResourceStockDto
    {
        public int ResourceStockId { get; set; }

        public int ResourceId { get; set; }

        public string ResourceName { get; set; } = string.Empty;

        public int Year { get; set; }

        public decimal OpeningBalance { get; set; }

    }
}
