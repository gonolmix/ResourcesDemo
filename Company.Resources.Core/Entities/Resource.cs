using System;
using System.Collections.Generic;

namespace Resources.Models;

public partial class Resource
{
    public int ResourceId { get; set; }

    public string Name { get; set; } = null!;

    public int? GostId { get; set; }

    public string? Characteristics { get; set; }

    public string? Unit { get; set; }

    public virtual ICollection<ContractResource> ContractResources { get; set; } = new List<ContractResource>();

    public virtual Gost? Gost { get; set; }

    public virtual ICollection<PlanSupply> PlanSupplies { get; set; } = new List<PlanSupply>();

    public virtual ICollection<ResourceFlow> ResourceFlows { get; set; } = new List<ResourceFlow>();

    public virtual ICollection<ResourceStock> ResourceStocks { get; set; } = new List<ResourceStock>();
    public override string ToString()
    {
        return $" Название: {Name}, Характеристика: {Characteristics}, Мера: {Unit}, {Gost?.Name}";
    }
}
