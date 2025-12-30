using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.Resources.Core.DTO
{
    public class UpdateResourceStockDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ресурс обязателен")]
        public int ResourceId { get; set; }

        [Required(ErrorMessage = "Год обязателен")]
        [Range(1900, int.MaxValue, ErrorMessage = "Год должен быть целым числом от 1900")]
        public int Year { get; set; }

        [Required(ErrorMessage = "Баланс обязателен")]
        [Range(0, double.MaxValue, ErrorMessage = "Баланс должен быть положиетльным числом")]
        public decimal OpeningBalance { get; set; }
    }
}
