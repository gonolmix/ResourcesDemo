using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;

namespace Resources.Models;

public partial class Gost
{
    public int GostId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Resource> Resources { get; set; } = new List<Resource>();
    public override string ToString()
    {
        return $" Название: {Name}";
    }
}
