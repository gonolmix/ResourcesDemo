using AutoMapper;
using Company.Resources.Application.IServices;
using Company.Resources.Core.DTO;
using Company.Resources.Core.Interfaces;
using Resources.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;

namespace Company.Resources.Application.Services
{
    public class GostService : IGostService
    {
        private readonly IGostRepository _gostRepository;
        private readonly IMapper _mapper;

        public GostService(IGostRepository gostRepository, IMapper mapper)
        {
            _gostRepository = gostRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<GostDto>> GetAllGostsAsync()
        {
            var gosts = await _gostRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<GostDto>>(gosts);
        }
        public async Task<GostDto> GetGostByIdAsync(int id)
        {
            var gost = await _gostRepository.GetByIdAsync(id);
            if (gost == null) return null;
            return _mapper.Map<GostDto>(gost);
        }
        public async Task AddGostAsync(CreateGostDto gostDto)
        {
            var gost = _mapper.Map<Gost>(gostDto);
            await _gostRepository.AddAsync(gost);
        }
        public async Task UpdateGostAsync(int id, UpdateGostDto gostDto)
        {
            var existingGost = await _gostRepository.GetByIdAsync(id);
            if (existingGost == null)
            {
                throw new KeyNotFoundException($"Gost with ID {id} not found.");
            }
            _mapper.Map(gostDto, existingGost);
            await _gostRepository.UpdateAsync(existingGost);
        }
        public async Task DeleteGostAsync(int id)
        {
            await _gostRepository.DeleteAsync(id);
        }
        public async Task<GostDto> GetGostByNameAsync(string gostName)
        {
            var gost = await _gostRepository.GetGostByNameAsync(gostName);
            return _mapper.Map<GostDto>(gost);
        }
        public async Task<IEnumerable<GostDto>> GetGostsByNameAsync(string gostName)
        {
            var gosts = await _gostRepository.GetGostsByNameAsync(gostName);
            return _mapper.Map<IEnumerable<GostDto>>(gosts);
        }
    }
}
