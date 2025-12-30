using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.Resources.Core.DTO
{
    public class SupplierDto
    {
        public int SupplierId { get; set; }

        public string Name { get; set; } = null!;

        public List<ContractDto> Contracts { get; set; } = new();
    }
}
