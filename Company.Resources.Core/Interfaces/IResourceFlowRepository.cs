using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Resources.Models;

namespace Company.Resources.Core.Interfaces
{
    public interface IResourceFlowRepository : IGenericRepository<ResourceFlow>
    {
        Task<IEnumerable<ResourceFlow>> GetResourceFlowsByResourceAsync(int resourceId);
        Task<IEnumerable<ResourceFlow>> GetResourceFlowsByYearAsync(int year);
    }
}
