using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.Resources.Core.DTO
{
    public class UpdateContractResourceDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Контракт обязателен")]
        public int ContractId { get; set; }

        [Required(ErrorMessage = "Ресурс обязателен")]
        public int ResourceId { get; set; }

        [Required(ErrorMessage = "Количество обязательно")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Количество должно быть целым положительным числом")]
        public decimal Qty { get; set; }
    }
}
