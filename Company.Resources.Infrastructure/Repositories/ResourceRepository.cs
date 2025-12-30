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
    public class ResourceRepository : GenericRepository<Resource>, IResourceRepository
    {
        public ResourceRepository(ResourceContext context) : base(context) { }

        public async Task<IEnumerable<Resource>> GetAllAsync()
        {
            return await _context.Resources
                .Include(r => r.Gost)
                .ToListAsync();
        }

        public async Task<Resource?> GetByIdAsync(int id)
        {
            return await _context.Resources
                .Include(r => r.Gost)
                .FirstOrDefaultAsync(r => r.ResourceId == id);
        }

        public async Task<IEnumerable<Resource>> GetResourcesByGostAsync(int gostId)
        {
            return await _context.Resources
                .Include(r => r.Gost)
                .Where(r => r.GostId == gostId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Resource>> GetResourcesByNameAsync(string name)
        {
            return await _context.Resources
                .Include(r => r.Gost)
                .Where(r => r.Name.Contains(name))
                .ToListAsync();
        }

    }
}
