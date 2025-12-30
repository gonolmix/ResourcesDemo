using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Resources.Models;

namespace Company.Resources.Core.DTO
{
    public class GostDto
    {
        public int GostId { get; set; }

        public string Name { get; set; } = null!;

        public List<ResourceDto> Resources { get; set; } = new();
    }
}
