using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Resources.Models;

namespace Company.Resources.Core.Interfaces
{
    public interface IResourceRepository : IGenericRepository<Resource>
    {
        Task<IEnumerable<Resource>> GetResourcesByGostAsync(int gostId);
        Task<IEnumerable<Resource>> GetResourcesByNameAsync(string resourceName);
    }
}
