using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.Resources.Core.DTO
{
    public class UpdateContractDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Номер контракта обязателен")]
        [StringLength( 40, ErrorMessage = "Слишком большой номер")]
        public string ContractNumber { get; set; } = null!;

        [Required(ErrorMessage = "Дата контракта обязательна")]
        public DateOnly ContractDate { get; set; }

        [Required(ErrorMessage = "Дата окончания контракта обязательна")]
        public DateOnly Deadline { get; set; }

        [Required(ErrorMessage = "Поставщик обязателен")]
        public int SupplierId { get; set; } 

        [Required(ErrorMessage = "Сотрудник обязателен")]
        public int EmployeeId { get; set; }
        public List<CreateContractResourceDto> ContractResources { get; set; } = new();
    }
}
