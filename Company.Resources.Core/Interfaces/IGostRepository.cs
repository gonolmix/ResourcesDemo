using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Resources.Models;

namespace Company.Resources.Core.Interfaces
{
    public interface IGostRepository : IGenericRepository<Gost>
    {
        Task<IEnumerable<Gost>> GetGostsByNameAsync(string gostName);
        Task<Gost> GetGostByNameAsync(string gostName);
    }
}
