using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.Resources.Core.DTO
{
    public class CreateSupplierDto
    {
        [Required(ErrorMessage = "Название/Имя обязательно!")]
        [StringLength(40, ErrorMessage ="Слишком большое название!")]
        public string Name { get; set; } = null!;
    }
}
