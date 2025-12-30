using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.Resources.Core.DTO
{
    public class UpdateEmployeeDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Имя сотрудника обязательно")]
        [StringLength(40, ErrorMessage = "Слишком большое имя, меняйте!")]
        public string FullName { get; set; } = null!;
    }
}
