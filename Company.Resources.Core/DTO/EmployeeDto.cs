using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Resources.Models;

namespace Company.Resources.Core.DTO
{
    public class EmployeeDto
    {
        public int EmployeeId { get; set; }

        public string FullName { get; set; } = null!;

        public List<ContractDto> Contracts { get; set; } = new();
    }
}
