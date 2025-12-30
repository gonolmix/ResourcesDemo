using Company.Resources.Core.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.Resources.Application.IServices
{
    public interface IGostService
    {
        Task<IEnumerable<GostDto>> GetAllGostsAsync();
        Task<GostDto> GetGostByIdAsync(int id);
        Task AddGostAsync(CreateGostDto gostDto);
        Task UpdateGostAsync(int id, UpdateGostDto gostDto);
        Task DeleteGostAsync(int id);
        Task<GostDto> GetGostByNameAsync(string gostName);
        Task<IEnumerable<GostDto>> GetGostsByNameAsync(string gostName);
    }
}
