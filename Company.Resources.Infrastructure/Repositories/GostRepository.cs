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
    public class GostRepository : GenericRepository<Gost>, IGostRepository
    {
        public GostRepository(ResourceContext context) : base(context) { }
        public async Task<IEnumerable<Gost>> GetGostsByNameAsync(string gostName)
        {
            return await _context.Gosts.Where(g => g.Name.Contains(gostName)).ToListAsync();
        }
        public async Task<Gost> GetGostByNameAsync(string gostName)
        {
            return await _context.Gosts.FirstOrDefaultAsync(g => g.Name == gostName);
        }
    }
}
