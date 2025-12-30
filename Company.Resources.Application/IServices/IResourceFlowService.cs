using Company.Resources.Core.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.Resources.Application.IServices
{
    public interface IResourceFlowService
    {
        Task<IEnumerable<ResourceFlowDto>> GetAllResourceFlowsAsync();
        Task<ResourceFlowDto> GetResourceFlowByIdAsync(int id);
        Task AddResourceFlowAsync(CreateResourceFlowDto resourceFlowDto);
        Task UpdateResourceFlowAsync(int id, UpdateResourceFlowDto resourceFlowDto);
        Task DeleteResourceFlowAsync(int id);
        Task<IEnumerable<ResourceFlowDto>> GetResourceFlowsByResource(int resourceId);
    }
}
