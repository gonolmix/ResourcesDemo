using Company.Resources.Core.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.Resources.Application.IServices
{
    public interface IResourceService
    {
        Task<IEnumerable<ResourceDto>> GetAllResourcesAsync();
        Task<ResourceDto> GetResourceByIdAsync(int id);
        Task AddResourceAsync(CreateResourceDto resourceDto);
        Task UpdateResourceAsync(int id, UpdateResourceDto productDto);
        Task DeleteResourceAsync(int id);
        Task<IEnumerable<ResourceDto>> GetResourcesByGostAsync(int resourceGostId);
        Task<IEnumerable<ResourceDto>> GetResourcesByNameAsync(string resourceName);

    }
}
