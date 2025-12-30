using AutoMapper;
using Company.Resources.Application.IServices;
using Company.Resources.Core.DTO;
using Company.Resources.Core.Interfaces;
using Resources.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.Resources.Application.Services
{
    public class ResourceFlowService : IResourceFlowService
    {
        private readonly IResourceFlowRepository _resourceFlowRepository;
        private readonly IGenericRepository<Resource> _resourceRepository;
        private readonly IMapper _mapper;

        public ResourceFlowService(IResourceFlowRepository resourceFlowRepository, IGenericRepository<Resource> resourceRepository, IMapper mapper)
        {
            _resourceFlowRepository = resourceFlowRepository;
            _resourceRepository = resourceRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ResourceFlowDto>> GetAllResourceFlowsAsync()
        {
            var resourceFlows = await _resourceFlowRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<ResourceFlowDto>>(resourceFlows);
        }
        public async Task<ResourceFlowDto> GetResourceFlowByIdAsync(int id)
        {
            var resourceFlow = await _resourceFlowRepository.GetByIdAsync(id);
            if (resourceFlow == null) return null;
            return _mapper.Map<ResourceFlowDto>(resourceFlow);
        }
        public async Task AddResourceFlowAsync(CreateResourceFlowDto resourceFlowDto)
        {
            var resourceFlow = _mapper.Map<ResourceFlow>(resourceFlowDto);
            await _resourceFlowRepository.AddAsync(resourceFlow);
        }
        public async Task UpdateResourceFlowAsync(int id, UpdateResourceFlowDto resourceFlowDto)
        {
            var existingResourceFlow = await _resourceFlowRepository.GetByIdAsync(id);
            if (existingResourceFlow == null)
            {
                throw new KeyNotFoundException($"Resource Flow with ID {id} not found.");
            }
            _mapper.Map(resourceFlowDto, existingResourceFlow);
            await _resourceFlowRepository.UpdateAsync(existingResourceFlow);
        }
        public async Task DeleteResourceFlowAsync(int id)
        {
            await _resourceFlowRepository.DeleteAsync(id);
        }
        public async Task<IEnumerable<ResourceFlowDto>> GetResourceFlowsByResource(int resourceId)
        {
            var resourceFlows = await _resourceFlowRepository.GetResourceFlowsByResourceAsync(resourceId);
            return _mapper.Map<IEnumerable<ResourceFlowDto>>(resourceFlows);
        }
    }
}
