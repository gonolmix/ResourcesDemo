using Company.Resources.Core.Interfaces;
using Company.Resources.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Resources.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.Resources.Infrastructure.Repositories
{
    public class ResourceFlowRepository : GenericRepository<ResourceFlow>, IResourceFlowRepository
    {
        public ResourceFlowRepository(ResourceContext context) : base(context) { }

        public async Task<IEnumerable<ResourceFlow>> GetResourceFlowsByResourceAsync(int resourceId)
        {
            return await _context.ResourcesFlows
                .Include(rf => rf.Resource)
                .Where(rf => rf.ResourceId == resourceId)
                .ToListAsync();
        }
        public async Task<IEnumerable<ResourceFlow>> GetAllAsync()
        {
            return await _context.ResourcesFlows
                         .Include(rf => rf.Resource)
                         .ToListAsync();
        }
        public async Task<ResourceFlow?> GetByIdAsync(int id)
        {
            return await _context.ResourcesFlows
                         .Include(rf => rf.Resource)
                         .FirstOrDefaultAsync(rf => rf.ResourceFlowId == id);
        }
        public async Task<IEnumerable<ResourceFlow>> GetResourceFlowsByYearAsync(int year)
        {
            return await _context.ResourcesFlows
                         .Include(rf => rf.Resource)
                         .Where(x => x.Year == year)
                         .ToListAsync();
        }
    }
}
