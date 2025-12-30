using Resources.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.Resources.Core.DTO
{
    public class ContractDto
    {
        public int ContractId { get; set; }

        public string ContractNumber { get; set; } = string.Empty!;

        public DateOnly ContractDate { get; set; }

        public DateOnly Deadline { get; set; }

        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty; // имя поставщика

        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; } = string.Empty; // имя сотрудника

        public List<ContractResourceDto> Resources { get; set; } = new();

    }
}
