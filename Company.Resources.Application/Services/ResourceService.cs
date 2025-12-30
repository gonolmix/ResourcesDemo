using AutoMapper;
using Company.Resources.Application.IServices;
using Company.Resources.Core.DTO;
using Company.Resources.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Resources.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.Resources.Application.Services
{
    public class ResourceService : IResourceService
    {
        private readonly IResourceRepository _resourceRepository;
        private readonly IGenericRepository<Gost> _gostRepository;
        private readonly IResourceFlowRepository _resourceFlowRepository;
        private readonly IMapper _mapper;

        public ResourceService(IResourceRepository resourceRepository, IGenericRepository<Gost> gostRepository, IResourceFlowRepository resourceFlowRepository, IMapper mapper)
        {
            _resourceRepository = resourceRepository;
            _gostRepository = gostRepository;
            _resourceFlowRepository = resourceFlowRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ResourceDto>> GetAllResourcesAsync()
        {
            var resources = await _resourceRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<ResourceDto>>(resources);
        }
        public async Task<ResourceDto> GetResourceByIdAsync(int id)
        {
            var resource = await _resourceRepository.GetByIdAsync(id);
            if (resource == null) return null;
            return _mapper.Map<ResourceDto>(resource);
        }
        public async Task AddResourceAsync(CreateResourceDto resourceDto)
        {
            var resource = _mapper.Map<Resource>(resourceDto);
            await _resourceRepository.AddAsync(resource);
        }
        public async Task UpdateResourceAsync(int id, UpdateResourceDto resourceDto)
        {
            var existingResource = await _resourceRepository.GetByIdAsync(id);
            if (existingResource == null)
            {
                throw new KeyNotFoundException($"Resource with ID {id} not found.");
            }
            _mapper.Map(resourceDto, existingResource);
            await _resourceRepository.UpdateAsync(existingResource);
        }
        public async Task DeleteResourceAsync(int id)
        {
            await _resourceRepository.DeleteAsync(id);
        }
        public async Task<IEnumerable<ResourceDto>> GetResourcesByGostAsync(int gostId)
        {
            var resources = await _resourceRepository.GetResourcesByGostAsync(gostId);
            return _mapper.Map<IEnumerable<ResourceDto>>(resources);
        }
        public async Task<IEnumerable<ResourceDto>> GetResourcesByNameAsync(string resourceName)
        {
            var resources = await _resourceRepository.GetResourcesByNameAsync(resourceName);
            return _mapper.Map<IEnumerable<ResourceDto>>(resources);
        }


    }
}
