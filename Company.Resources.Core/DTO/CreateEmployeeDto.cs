using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.Resources.Core.DTO
{
    public class CreateEmployeeDto
    {
        [Required(ErrorMessage = "Имя сотрудника обязательно")]
        [StringLength(40, ErrorMessage = "Слишком большое имя, сходите в паспартный стол.")]
        public string FullName { get; set; } = null!;

    }
}
